
using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace EczaneOtomasyonu.Services
{
    public class OpenFdaParser
    {
        public Dictionary<string, string> BilgileriAyristir(string json)
        {
            Dictionary<string, string> bilgiler =
                new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(json))
                return bilgiler;

            try
            {
                JObject root = JObject.Parse(json);
                JArray results = root["results"] as JArray;

                if (results == null || results.Count == 0)
                    return bilgiler;

                // ÖNEMLİ:
                // Farklı FDA ürünlerinin bilgilerini birleştirmiyoruz.
                // Yalnızca ilk eşleşmiş kayıt kullanılıyor.
                JObject ilac = results[0] as JObject;

                if (ilac == null)
                    return bilgiler;

                JObject openFda = ilac["openfda"] as JObject;

                // 1. ÜRÜN ADI
                List<string> urunAdlari = new List<string>();

                if (openFda != null)
                {
                    DegerleriEkle(urunAdlari, openFda["brand_name"]);

                    ListeyiEkle(
                        bilgiler,
                        urunAdlari,
                        "FDA Ürün Adı");
                }

                // 2. ETKEN MADDE
                // Öncelik substance_name alanında.
                List<string> etkenMaddeler = new List<string>();

                if (openFda != null)
                {
                    DegerleriEkle(
                        etkenMaddeler,
                        openFda["substance_name"]);

                    // substance_name yoksa generic_name kullanılır.
                    if (etkenMaddeler.Count == 0)
                    {
                        DegerleriEkle(
                            etkenMaddeler,
                            openFda["generic_name"]);
                    }

                    ListeyiEkle(
                        bilgiler,
                        etkenMaddeler,
                        "FDA Etken Madde");
                }

                // 3. KULLANIM AMACI
                List<string> kullanimAmaclari =
                    new List<string>();

                DegerleriEkle(
                    kullanimAmaclari,
                    ilac["purpose"]);

                DegerleriEkle(
                    kullanimAmaclari,
                    ilac["indications_and_usage"]);

                ListeyiEkle(
                    bilgiler,
                    kullanimAmaclari,
                    "Kullanım Amacı");

                // 4. RİSKLİ DURUMLAR
                List<string> riskler = new List<string>();

                RiskEkle(
                    riskler,
                    ilac,
                    "boxed_warning",
                    "Önemli uyarılar");

                RiskEkle(
                    riskler,
                    ilac,
                    "warnings",
                    "Uyarılar");

                RiskEkle(
                    riskler,
                    ilac,
                    "contraindications",
                    "Kullanılmaması gereken durumlar");

                RiskEkle(
                    riskler,
                    ilac,
                    "precautions",
                    "Önlemler");

                RiskEkle(
                    riskler,
                    ilac,
                    "adverse_reactions",
                    "Yan etkiler");

                ListeyiEkle(
                    bilgiler,
                    riskler,
                    "Riskli Durumlar");

                // 5. YAN ETKİLER
                List<string> yanEtkiler =
                    new List<string>();

                DegerleriEkle(
                    yanEtkiler,
                    ilac["adverse_reactions"]);

                ListeyiEkle(
                    bilgiler,
                    yanEtkiler,
                    "Yan Etkiler");

                // 6. İLAÇ ETKİLEŞİMLERİ
                List<string> etkilesimler =
                    new List<string>();

                DegerleriEkle(
                    etkilesimler,
                    ilac["drug_interactions"]);

                ListeyiEkle(
                    bilgiler,
                    etkilesimler,
                    "Etiket İçindeki Etkileşim Bilgisi");

                // 7. İLAÇ GRUBU
                if (openFda != null)
                {
                    List<string> ilacGruplari =
                        new List<string>();

                    DegerleriEkle(
                        ilacGruplari,
                        openFda["pharm_class_epc"]);

                    ListeyiEkle(
                        bilgiler,
                        ilacGruplari,
                        "İlaç Grubu");

                    // 8. ETKİ MEKANİZMASI
                    List<string> mekanizmalar =
                        new List<string>();

                    DegerleriEkle(
                        mekanizmalar,
                        openFda["pharm_class_moa"]);

                    ListeyiEkle(
                        bilgiler,
                        mekanizmalar,
                        "Etki Mekanizması");

                    // 9. ÜRETİCİ
                    List<string> ureticiler =
                        new List<string>();

                    DegerleriEkle(
                        ureticiler,
                        openFda["manufacturer_name"]);

                    ListeyiEkle(
                        bilgiler,
                        ureticiler,
                        "Üretici");
                }
            }
            catch (Exception)
            {
                return new Dictionary<string, string>();
            }

            return bilgiler;
        }

        private void RiskEkle(
            List<string> riskler,
            JObject ilac,
            string alan,
            string baslik)
        {
            if (ilac == null || ilac[alan] == null)
                return;

            List<string> degerler = new List<string>();

            DegerleriEkle(
                degerler,
                ilac[alan]);

            foreach (string deger in degerler)
            {
                string riskMetni =
                    baslik + ":" +
                    Environment.NewLine +
                    deger;

                if (!riskler.Contains(riskMetni))
                {
                    riskler.Add(riskMetni);
                }
            }
        }

        private void DegerleriEkle(
            List<string> liste,
            JToken veri)
        {
            if (veri == null)
                return;

            JArray dizi = veri as JArray;

            if (dizi != null)
            {
                foreach (JToken eleman in dizi)
                {
                    string deger =
                        eleman.ToString().Trim();

                    if (!string.IsNullOrWhiteSpace(deger) &&
                        !liste.Contains(deger))
                    {
                        liste.Add(deger);
                    }
                }
            }
            else
            {
                string deger =
                    veri.ToString().Trim();

                if (!string.IsNullOrWhiteSpace(deger) &&
                    !liste.Contains(deger))
                {
                    liste.Add(deger);
                }
            }
        }

        private void ListeyiEkle(
            Dictionary<string, string> bilgiler,
            List<string> liste,
            string anahtar)
        {
            if (liste == null || liste.Count == 0)
                return;

            bilgiler[anahtar] = string.Join(
                Environment.NewLine +
                Environment.NewLine,
                liste);
        }
    }
}
