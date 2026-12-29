
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace EczaneOtomasyonu.Services
{
    public class OpenFdaService
    {
        private static readonly HttpClient client = new HttpClient();

        static OpenFdaService()
        {
            client.Timeout = TimeSpan.FromSeconds(25);
        }

        public async Task<string> IlacBilgisiGetirAsync(string ilacAdi)
        {
            if (string.IsNullOrWhiteSpace(ilacAdi))
                return null;

            string temizAd = Temizle(ilacAdi);
            string normalizeAd = Normalize(temizAd);

            string[] kelimeler = AnlamliKelimeler(ilacAdi);

            if (kelimeler.Length == 0)
                return null;

            string[] alanlar =
            {
                "openfda.brand_name",
                "openfda.generic_name",
                "openfda.substance_name"
            };

            JObject enIyiKayit = null;
            int enYuksekPuan = 0;

            // 1. ÖNCE TAM İSİM ARAMASI
            foreach (string alan in alanlar)
            {
                string json = await AramaYapAsync(
                    alan,
                    "\"" + temizAd + "\"");

                JObject aday = EnIyiKaydiSec(
                    json,
                    kelimeler,
                    normalizeAd,
                    out int puan);

                if (aday != null && puan > enYuksekPuan)
                {
                    enIyiKayit = aday;
                    enYuksekPuan = puan;
                }
            }

            // Tam isim eşleşmesi bulunduysa diğer aramalara gerek yok.
            if (enIyiKayit != null && enYuksekPuan >= 1000)
                return SonucuHazirla(enIyiKayit);

            // 2. TAM EŞLEŞME YOKSA KELİMELERLE ARAMA
            foreach (string alan in alanlar)
            {
                foreach (string kelime in kelimeler)
                {
                    string json = await AramaYapAsync(
                        alan,
                        "\"" + kelime + "\"");

                    JObject aday = EnIyiKaydiSec(
                        json,
                        kelimeler,
                        normalizeAd,
                        out int puan);

                    if (aday != null && puan > enYuksekPuan)
                    {
                        enIyiKayit = aday;
                        enYuksekPuan = puan;
                    }
                }
            }

            if (enIyiKayit == null)
                return null;

            return SonucuHazirla(enIyiKayit);
        }

        private async Task<string> AramaYapAsync(
            string alan,
            string deger)
        {
            string arama = alan + ":" + deger;

            string url =
                "https://api.fda.gov/drug/label.json?search=" +
                Uri.EscapeDataString(arama) +
                "&limit=50";

            try
            {
                using (HttpResponseMessage response =
                    await client.GetAsync(url))
                {
                    if (response.StatusCode == HttpStatusCode.NotFound)
                        return null;

                    if (!response.IsSuccessStatusCode)
                        return null;

                    return await response.Content.ReadAsStringAsync();
                }
            }
            catch (TaskCanceledException)
            {
                return null;
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        private JObject EnIyiKaydiSec(
            string json,
            string[] arananKelimeler,
            string normalizeAd,
            out int enYuksekPuan)
        {
            enYuksekPuan = 0;

            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                JObject root = JObject.Parse(json);
                JArray results = root["results"] as JArray;

                if (results == null || results.Count == 0)
                    return null;

                JObject enIyiKayit = null;

                foreach (JToken token in results)
                {
                    JObject kayit = token as JObject;

                    if (kayit == null)
                        continue;

                    JObject openFda =
                        kayit["openfda"] as JObject;

                    if (openFda == null)
                        continue;

                    int puan = KayitPuaniHesapla(
                        openFda,
                        arananKelimeler,
                        normalizeAd);

                    if (puan > enYuksekPuan)
                    {
                        enYuksekPuan = puan;
                        enIyiKayit = kayit;
                    }
                }

                return enIyiKayit;
            }
            catch
            {
                return null;
            }
        }

        private int KayitPuaniHesapla(
            JObject openFda,
            string[] arananKelimeler,
            string normalizeAd)
        {
            int enYuksekPuan = 0;

            // Öncelik sırası:
            // Marka adı > jenerik ad > etken madde adı

            string[] alanlar =
            {
                "brand_name",
                "generic_name",
                "substance_name"
            };

            int[] alanPuanlari =
            {
                30,
                20,
                10
            };

            for (int i = 0; i < alanlar.Length; i++)
            {
                List<string> adaylar = new List<string>();

                Ekle(adaylar, openFda[alanlar[i]]);

                foreach (string aday in adaylar)
                {
                    string normalizeAday = Normalize(aday);

                    if (string.IsNullOrWhiteSpace(normalizeAday))
                        continue;

                    bool tumKelimelerVar = true;

                    foreach (string kelime in arananKelimeler)
                    {
                        if (!KelimeVarMi(normalizeAday, kelime))
                        {
                            tumKelimelerVar = false;
                            break;
                        }
                    }

                    if (!tumKelimelerVar)
                        continue;

                    int puan = 500 + alanPuanlari[i];

                    // Tam isim eşleşmesi en yüksek önceliğe sahiptir.
                    if (normalizeAday == normalizeAd)
                    {
                        puan = 1000 + alanPuanlari[i];
                    }
                    // İsim doğrudan aranan ifadeyle başlıyorsa
                    // güçlü bir eşleşme kabul edilir.
                    else if (normalizeAday.StartsWith(
                        normalizeAd + " "))
                    {
                        puan = 700 + alanPuanlari[i];
                    }

                    if (puan > enYuksekPuan)
                        enYuksekPuan = puan;
                }
            }

            return enYuksekPuan;
        }

        private bool KelimeVarMi(
            string metin,
            string kelime)
        {
            string desen =
                @"(^|\s)" +
                Regex.Escape(kelime) +
                @"(\s|$)";

            return Regex.IsMatch(metin, desen);
        }

        private string SonucuHazirla(JObject kayit)
        {
            JObject sonuc = new JObject
            {
                ["results"] = new JArray
                {
                    kayit
                }
            };

            return sonuc.ToString();
        }

        private void Ekle(
            List<string> liste,
            JToken token)
        {
            if (token == null)
                return;

            JArray dizi = token as JArray;

            if (dizi != null)
            {
                foreach (JToken item in dizi)
                {
                    string deger = item.ToString().Trim();

                    if (!string.IsNullOrWhiteSpace(deger) &&
                        !liste.Contains(deger))
                    {
                        liste.Add(deger);
                    }
                }
            }
            else
            {
                string deger = token.ToString().Trim();

                if (!string.IsNullOrWhiteSpace(deger) &&
                    !liste.Contains(deger))
                {
                    liste.Add(deger);
                }
            }
        }

        private string[] AnlamliKelimeler(string metin)
        {
            string[] gereksiz =
            {
                "mg", "mcg", "g", "gr", "ml",
                "tablet", "tableti", "tablets",
                "kapsul", "kapsül", "capsule",
                "film", "kapli", "kaplı",
                "oral", "cozelti", "çözelti",
                "surup", "şurup", "enjeksiyon",
                "ampul", "damla"
            };

            return Normalize(metin)
                .Split(new char[] { ' ' },
                    StringSplitOptions.RemoveEmptyEntries)
                .Where(x => !gereksiz.Contains(x))
                .Where(x => !Regex.IsMatch(x, @"^\d+$"))
                .Distinct()
                .ToArray();
        }

        private string Normalize(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return "";

            metin = metin.ToLowerInvariant();

            metin = metin
                .Replace("ı", "i")
                .Replace("ü", "u")
                .Replace("ö", "o")
                .Replace("ş", "s")
                .Replace("ğ", "g")
                .Replace("ç", "c");

            metin = Regex.Replace(
                metin,
                @"[^a-z0-9]+",
                " ");

            return Regex.Replace(
                metin,
                @"\s+",
                " ").Trim();
        }

        private string Temizle(string metin)
        {
            return Regex.Replace(
                metin.Trim(),
                @"\s+",
                " ")
                .Replace("\\", " ")
                .Replace("\"", " ")
                .Replace(":", " ")
                .Trim();
        }
    }
}
