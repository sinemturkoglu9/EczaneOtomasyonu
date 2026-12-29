
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using EczaneOtomasyonu.Services;

namespace EczaneOtomasyonu.Business
{
    public class IlacEtkilesimManager
    {
        private readonly OpenFdaService openFdaService;
        private readonly OpenFdaParser openFdaParser;
        private readonly TurkiyeIlacService turkiyeIlacService;
        private readonly AiIlacService aiIlacService;

        private const int MaxAlanUzunlugu = 1200;

        public IlacEtkilesimManager()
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

        public async Task<Dictionary<string, string>>
            IlaclariKarsilastirAsync(List<string> ilaclar)
        {
            Dictionary<string, string> sonuc =
                new Dictionary<string, string>();

            Dictionary<string, string> tumKaynaklar =
                new Dictionary<string, string>();

            List<string> temizIlaclar = new List<string>();
            List<string> etkenMaddeler = new List<string>();

            if (ilaclar != null)
            {
                foreach (string ilac in ilaclar)
                {
                    if (!string.IsNullOrWhiteSpace(ilac))
                        temizIlaclar.Add(ilac.Trim());
                }
            }

            if (temizIlaclar.Count < 2)
            {
                sonuc["Durum"] = "En az iki ilaç girilmelidir.";
                return sonuc;
            }

            foreach (string ilacAdi in temizIlaclar)
            {
                Dictionary<string, string> fdaBilgileri =
                    new Dictionary<string, string>(
                        StringComparer.OrdinalIgnoreCase);

                Dictionary<string, string> turkiyeBilgileri =
                    new Dictionary<string, string>(
                        StringComparer.OrdinalIgnoreCase);

                Dictionary<string, string> birlesikBilgiler =
                    new Dictionary<string, string>(
                        StringComparer.OrdinalIgnoreCase);

                string kaynakDurumu = "";

                // 1. ÖNCE OPENFDA: İlaç adıyla ara.
                try
                {
                    string json =
                        await openFdaService.IlacBilgisiGetirAsync(ilacAdi);

                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        Dictionary<string, string> bilgiler =
                            openFdaParser.BilgileriAyristir(json);

                        if (bilgiler != null)
                            fdaBilgileri = bilgiler;
                    }
                }
                catch (Exception ex)
                {
                    tumKaynaklar[ilacAdi + " - FDA Hatası"] = ex.Message;
                }

                // 2. TÜRKİYE JSON: FDA'da eksik kalan bilgileri tamamla.
                if (turkiyeIlacService != null)
                {
                    try
                    {
                        Dictionary<string, string> bilgiler =
                            turkiyeIlacService.IlacBilgileriniGetir(ilacAdi);

                        if (bilgiler != null)
                            turkiyeBilgileri = bilgiler;
                    }
                    catch (Exception ex)
                    {
                        tumKaynaklar[ilacAdi + " - Türkiye Hatası"] =
                            ex.Message;
                    }
                }

                // 3. Türkiye JSON'dan etken madde geldiyse
                // FDA'da bu etken maddeyi de ara.
                string turkiyeEtkenMadde = null;

                turkiyeBilgileri.TryGetValue(
                    "Etken Madde", out turkiyeEtkenMadde);

                string fdaEtkenMadde = null;

                fdaBilgileri.TryGetValue(
                    "FDA Etken Madde", out fdaEtkenMadde);

                if (string.IsNullOrWhiteSpace(fdaEtkenMadde))
                {
                    fdaBilgileri.TryGetValue(
                        "Etken Madde", out fdaEtkenMadde);
                }

                if (string.IsNullOrWhiteSpace(fdaEtkenMadde) &&
                    !string.IsNullOrWhiteSpace(turkiyeEtkenMadde))
                {
                    try
                    {
                        string json =
                            await openFdaService.IlacBilgisiGetirAsync(
                                turkiyeEtkenMadde.Trim());

                        if (!string.IsNullOrWhiteSpace(json))
                        {
                            Dictionary<string, string> ekFdaBilgileri =
                                openFdaParser.BilgileriAyristir(json);

                            if (ekFdaBilgileri != null)
                            {
                                foreach (KeyValuePair<string, string> bilgi
                                    in ekFdaBilgileri)
                                {
                                    if (!fdaBilgileri.ContainsKey(bilgi.Key))
                                    {
                                        fdaBilgileri[bilgi.Key] =
                                            bilgi.Value;
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        tumKaynaklar[
                            ilacAdi + " - FDA Etken Madde Arama Hatası"] =
                            ex.Message;
                    }
                }

                // 4. ALAN BAZINDA BİRLEŞTİR:
                // FDA öncelikli, eksik alanlarda Türkiye JSON.
                foreach (KeyValuePair<string, string> bilgi in fdaBilgileri)
                {
                    if (!string.IsNullOrWhiteSpace(bilgi.Value))
                    {
                        birlesikBilgiler[bilgi.Key] = bilgi.Value;

                        tumKaynaklar[
                            ilacAdi + " - FDA - " + bilgi.Key] =
                            Kisalt(bilgi.Value, MaxAlanUzunlugu);
                    }
                }

                foreach (KeyValuePair<string, string> bilgi in turkiyeBilgileri)
                {
                    if (!string.IsNullOrWhiteSpace(bilgi.Value))
                    {
                        if (!birlesikBilgiler.ContainsKey(bilgi.Key) ||
                            string.IsNullOrWhiteSpace(
                                birlesikBilgiler[bilgi.Key]))
                        {
                            birlesikBilgiler[bilgi.Key] = bilgi.Value;
                        }

                        tumKaynaklar[
                            ilacAdi + " - Türkiye - " + bilgi.Key] =
                            Kisalt(bilgi.Value, MaxAlanUzunlugu);
                    }
                }

                // 5. ETKEN MADDE BİLGİSİNİ BELİRLE.
                string bulunanEtkenMadde = null;

                birlesikBilgiler.TryGetValue(
                    "FDA Etken Madde", out bulunanEtkenMadde);

                if (string.IsNullOrWhiteSpace(bulunanEtkenMadde))
                {
                    birlesikBilgiler.TryGetValue(
                        "Etken Madde", out bulunanEtkenMadde);
                }

                if (!string.IsNullOrWhiteSpace(bulunanEtkenMadde))
                {
                    etkenMaddeler.Add(
                        ilacAdi + ": " + bulunanEtkenMadde);
                }
                else
                {
                    etkenMaddeler.Add(
                        ilacAdi + ": Resmî kaynaklarda etken madde bulunamadı; AI değerlendirmesi bekleniyor.");
                }

                if (fdaBilgileri.Count > 0 &&
                    turkiyeBilgileri.Count > 0)
                {
                    kaynakDurumu = "OpenFDA + Türkiye ilac.json";
                }
                else if (fdaBilgileri.Count > 0)
                {
                    kaynakDurumu = "OpenFDA";
                }
                else if (turkiyeBilgileri.Count > 0)
                {
                    kaynakDurumu = "Türkiye ilac.json";
                }
                else
                {
                    kaynakDurumu = "Resmî kaynaklarda kayıt bulunamadı";
                }

                tumKaynaklar["Kullanılan Kaynak - " + ilacAdi] =
                    kaynakDurumu;

                if (birlesikBilgiler.Count == 0)
                {
                    tumKaynaklar[
                        ilacAdi + " - Bilgi Durumu"] =
                        "Bu ilaç için resmî kaynaklardan bilgi elde edilemedi. " +
                        "İlaç adı üzerinden AI genel değerlendirmesi isteniyor.";
                }
            }

            sonuc["Etken Maddeler"] =
                string.Join(Environment.NewLine, etkenMaddeler);

            // 6. BÜTÜN İLAÇLARI TEK AI İSTEĞİYLE DEĞERLENDİR.
            try
            {
                string aiJson =
                    await aiIlacService.IlacEtkilesiminiTurkceAciklaAsync(
                        temizIlaclar,
                        tumKaynaklar);

                JObject ai = JObject.Parse(aiJson);

                sonuc["Etken Maddeler"] =
                    DegerAl(ai, "EtkenMaddeler",
                        sonuc["Etken Maddeler"]);

                sonuc["Etkileşim Sonuçları"] =
                    DegerAl(ai, "EtkilesimSonuclari",
                        "Etkileşim değerlendirmesi oluşturulamadı.");

                sonuc["Olası Yan Etkiler"] =
                    DegerAl(ai, "YanEtki",
                        "Yan etki bilgisi oluşturulamadı.");

                sonuc["Risk Değerlendirmesi"] =
                    DegerAl(ai, "Risk",
                        "Risk değerlendirmesi oluşturulamadı.");

                sonuc["Güvenlik Uyarıları"] =
                    DegerAl(ai, "Guvenlik",
                        "Güvenlik değerlendirmesi oluşturulamadı.");

                sonuc["Yapay Zekâ Değerlendirmesi"] =
                    DegerAl(ai, "Ozet",
                        "Yapay zekâ özeti oluşturulamadı.");

                sonuc["Durum"] =
                    temizIlaclar.Count +
                    " ilaç için kaynak araştırması ve AI değerlendirmesi tamamlandı.";
            }
            catch (Exception ex)
            {
                sonuc["Etkileşim Sonuçları"] =
                    "AI değerlendirmesi alınamadı.";

                sonuc["Olası Yan Etkiler"] =
                    "AI bağlantısı olmadığı için değerlendirilemedi.";

                sonuc["Risk Değerlendirmesi"] =
                    "Risk değerlendirmesi oluşturulamadı.";

                sonuc["Güvenlik Uyarıları"] =
                    "Doktor veya eczacı değerlendirmesi gereklidir.";

                sonuc["Yapay Zekâ Değerlendirmesi"] =
                    "AI bağlantı hatası: " + ex.Message;

                sonuc["Durum"] =
                    "Kaynak araştırması tamamlandı ancak AI değerlendirmesi başarısız oldu.";
            }

            return sonuc;
        }

        private string DegerAl(
            JObject veri,
            string alan,
            string varsayilan)
        {
            JToken token = veri[alan];

            if (token == null ||
                string.IsNullOrWhiteSpace(token.ToString()))
            {
                return varsayilan;
            }

            return token.ToString().Trim();
        }

        private string Kisalt(string metin, int maxUzunluk)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return "";

            metin = metin.Trim();

            if (metin.Length <= maxUzunluk)
                return metin;

            return metin.Substring(0, maxUzunluk) + "...";
        }
    }
}
