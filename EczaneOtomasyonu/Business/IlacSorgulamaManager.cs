
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using EczaneOtomasyonu.Services;

namespace EczaneOtomasyonu.Business
{
    public class IlacSorgulamaManager
    {
        private readonly OpenFdaService openFdaService;
        private readonly OpenFdaParser openFdaParser;
        private readonly TurkiyeIlacService turkiyeIlacService;
        private readonly AiIlacService aiIlacService;

        public IlacSorgulamaManager()
        {
            openFdaService = new OpenFdaService();
            openFdaParser = new OpenFdaParser();
            aiIlacService = new AiIlacService();

            try
            {
                turkiyeIlacService = new TurkiyeIlacService();
            }
            catch
            {
                turkiyeIlacService = null;
            }
        }

        public async Task<Dictionary<string, string>> IlacSorgulaAsync(
            string ilacAdi)
        {
            Dictionary<string, string> sonuc =
                new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(ilacAdi))
                return sonuc;

            ilacAdi = ilacAdi.Trim();
            sonuc["İlaç Adı"] = ilacAdi;

            // 1. OPENFDA
            Dictionary<string, string> fda =
                new Dictionary<string, string>();

            try
            {
                string json =
                    await openFdaService.IlacBilgisiGetirAsync(ilacAdi);

                if (!string.IsNullOrWhiteSpace(json))
                    fda = openFdaParser.BilgileriAyristir(json);
            }
            catch (Exception ex)
            {
                sonuc["OpenFDA Hatası"] = ex.Message;
            }

            // 2. TÜRKİYE JSON
            Dictionary<string, string> turkiye =
                new Dictionary<string, string>();

            if (turkiyeIlacService != null)
            {
                try
                {
                    turkiye =
                        turkiyeIlacService.IlacBilgileriniGetir(ilacAdi);
                }
                catch (Exception ex)
                {
                    sonuc["Türkiye Veri Hatası"] = ex.Message;
                }
            }

            // 3. ETKEN MADDE: FDA -> TÜRKİYE -> AI
            string etkenMadde =
                DegerGetir(fda, "FDA Etken Madde");

            string etkenKaynak = "OpenFDA";

            if (!GecerliMi(etkenMadde))
            {
                etkenMadde =
                    DegerGetir(turkiye, "Etken Madde");

                etkenKaynak = "Türkiye ilaç JSON";
            }

            // 4. KULLANIM AMACI: FDA -> TÜRKİYE -> AI
            string kullanimAmaci =
                DegerGetir(fda, "Kullanım Amacı");

            string kullanimKaynak = "OpenFDA";

            if (!GecerliMi(kullanimAmaci))
            {
                kullanimAmaci =
                    DegerGetir(turkiye, "Kullanım Amacı");

                kullanimKaynak = "Türkiye ilaç JSON";
            }

            // 5. RİSK: FDA -> TÜRKİYE -> AI
            string riskliDurumlar =
                DegerGetir(fda, "Riskli Durumlar");

            string riskKaynak = "OpenFDA";

            if (!GecerliMi(riskliDurumlar))
            {
                riskliDurumlar =
                    DegerGetir(turkiye, "Riskli Durumlar");

                riskKaynak = "Türkiye ilaç JSON";
            }

            Dictionary<string, string> mevcutBilgiler =
                new Dictionary<string, string>();

            mevcutBilgiler["Etken Madde"] = etkenMadde;
            mevcutBilgiler["Kullanım Amacı"] = kullanimAmaci;
            mevcutBilgiler["Riskli Durumlar"] = riskliDurumlar;

            // 6. EKSİK ETKEN MADDE
            if (!GecerliMi(etkenMadde))
            {
                try
                {
                    etkenMadde =
                        await aiIlacService.EksikIlacAlaniniTamamlaAsync(
                            ilacAdi,
                            "Etken Madde",
                            mevcutBilgiler);

                    if (GecerliMi(etkenMadde))
                        etkenKaynak = "Yapay zekâ";
                }
                catch (Exception ex)
                {
                    sonuc["AI Etken Madde Hatası"] = ex.Message;
                }
            }

            mevcutBilgiler["Etken Madde"] = etkenMadde;

            // 7. EKSİK KULLANIM AMACI
            if (!GecerliMi(kullanimAmaci))
            {
                try
                {
                    kullanimAmaci =
                        await aiIlacService.EksikIlacAlaniniTamamlaAsync(
                            ilacAdi,
                            "Kullanım Amacı",
                            mevcutBilgiler);

                    if (GecerliMi(kullanimAmaci))
                        kullanimKaynak = "Yapay zekâ";
                }
                catch (Exception ex)
                {
                    sonuc["AI Kullanım Amacı Hatası"] = ex.Message;
                }
            }

            mevcutBilgiler["Kullanım Amacı"] = kullanimAmaci;

            // 8. EKSİK RİSK BİLGİSİ
            if (!GecerliMi(riskliDurumlar))
            {
                try
                {
                    riskliDurumlar =
                        await aiIlacService.EksikIlacAlaniniTamamlaAsync(
                            ilacAdi,
                            "Riskli Durumlar",
                            mevcutBilgiler);

                    if (GecerliMi(riskliDurumlar))
                        riskKaynak = "Yapay zekâ";
                }
                catch (Exception ex)
                {
                    sonuc["AI Risk Hatası"] = ex.Message;
                }
            }

            // 9. FDA BİLGİLERİNİ TÜRKÇEYE ÇEVİR
            Dictionary<string, string> cevrilecekBilgiler =
                new Dictionary<string, string>();

            if (etkenKaynak == "OpenFDA" &&
                GecerliMi(etkenMadde))
            {
                cevrilecekBilgiler["Etken Madde"] = etkenMadde;
            }

            if (kullanimKaynak == "OpenFDA" &&
                GecerliMi(kullanimAmaci))
            {
                cevrilecekBilgiler["Kullanım Amacı"] =
                    kullanimAmaci;
            }

            if (riskKaynak == "OpenFDA" &&
                GecerliMi(riskliDurumlar))
            {
                cevrilecekBilgiler["Riskli Durumlar"] =
                    riskliDurumlar;
            }

            if (cevrilecekBilgiler.Count > 0)
            {
                try
                {
                    Dictionary<string, string> ceviri =
                        await aiIlacService.IlacBilgileriniTurkceyeCevirAsync(
                            cevrilecekBilgiler);

                    if (ceviri.ContainsKey("Etken Madde") &&
                        GecerliMi(ceviri["Etken Madde"]))
                    {
                        etkenMadde = ceviri["Etken Madde"];
                    }

                    if (ceviri.ContainsKey("Kullanım Amacı") &&
                        GecerliMi(ceviri["Kullanım Amacı"]))
                    {
                        kullanimAmaci = ceviri["Kullanım Amacı"];
                    }

                    if (ceviri.ContainsKey("Riskli Durumlar") &&
                        GecerliMi(ceviri["Riskli Durumlar"]))
                    {
                        riskliDurumlar = ceviri["Riskli Durumlar"];
                    }
                }
                catch (Exception ex)
                {
                    sonuc["AI Çeviri Hatası"] = ex.Message;
                }
            }

            // 10. ALANLARI SONUCA EKLE
            sonuc["Etken Madde"] = SonucYaz(
                etkenMadde,
                "Etken madde bilgisi bulunamadı.");

            sonuc["Kullanım Amacı"] = SonucYaz(
                kullanimAmaci,
                "Kullanım amacı bilgisi bulunamadı.");

            sonuc["Riskli Durumlar"] = SonucYaz(
                riskliDurumlar,
                "Risk bilgisi bulunamadı.");

            sonuc["Kaynak - Etken Madde"] = etkenKaynak;
            sonuc["Kaynak - Kullanım Amacı"] = kullanimKaynak;
            sonuc["Kaynak - Riskli Durumlar"] = riskKaynak;

            // 11. TÜRKÇE AI ÖZETİ
            try
            {
                Dictionary<string, string> ozetBilgileri =
                    new Dictionary<string, string>();

                ozetBilgileri["Etken Madde"] =
                    sonuc["Etken Madde"];

                ozetBilgileri["Kullanım Amacı"] =
                    sonuc["Kullanım Amacı"];

                ozetBilgileri["Riskli Durumlar"] =
                    sonuc["Riskli Durumlar"];

                string aiOzet =
                    await aiIlacService.IlacBilgileriniTurkceAciklaAsync(
                        ilacAdi,
                        ozetBilgileri);

                JObject aiJson = JObject.Parse(aiOzet);

                string ozet = (string)aiJson["Ozet"];

                sonuc["Türkçe Açıklama"] =
                    GecerliMi(ozet)
                    ? ozet
                    : "İlaç özeti oluşturulamadı.";
            }
            catch (Exception ex)
            {
                sonuc["Türkçe Açıklama"] =
                    "İlaç özeti oluşturulamadı.";

                sonuc["AI Özet Hatası"] = ex.Message;
            }

            // 12. DURUM
            StringBuilder hataBilgileri = new StringBuilder();

            foreach (KeyValuePair<string, string> bilgi in sonuc)
            {
                if (bilgi.Key.Contains("Hatası") &&
                    !string.IsNullOrWhiteSpace(bilgi.Value))
                {
                    hataBilgileri.AppendLine(
                        bilgi.Key + ": " + bilgi.Value);
                }
            }

            sonuc["Durum"] =
                hataBilgileri.Length > 0
                ? hataBilgileri.ToString()
                : "Sorgulama tamamlandı.";

            return sonuc;
        }

        private string DegerGetir(
            Dictionary<string, string> bilgiler,
            string anahtar)
        {
            if (bilgiler == null)
                return null;

            string deger;

            if (bilgiler.TryGetValue(anahtar, out deger))
                return GecerliMi(deger) ? deger.Trim() : null;

            return null;
        }

        private bool GecerliMi(string deger)
        {
            if (string.IsNullOrWhiteSpace(deger))
                return false;

            string metin = deger.Trim();

            return !metin.Equals(
                       "Bilgi bulunamadı.",
                       StringComparison.OrdinalIgnoreCase)
                && !metin.Equals(
                       "Etken madde bilgisi bulunamadı.",
                       StringComparison.OrdinalIgnoreCase)
                && !metin.Equals(
                       "Yok",
                       StringComparison.OrdinalIgnoreCase);
        }

        private string SonucYaz(
            string deger,
            string varsayilan)
        {
            return GecerliMi(deger) ? deger : varsayilan;
        }
    }
}
