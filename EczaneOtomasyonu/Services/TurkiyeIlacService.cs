
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace EczaneOtomasyonu.Services
{
    public class TurkiyeIlacService
    {
        private readonly Dictionary<string, JObject> ilaclar;

        public TurkiyeIlacService()
        {
            string yol = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data",
                "ilac.json");

            if (!File.Exists(yol))
            {
                throw new FileNotFoundException(
                    "İlaç JSON dosyası bulunamadı: " + yol);
            }

            string json = File.ReadAllText(yol);

            if (string.IsNullOrWhiteSpace(json))
            {
                throw new InvalidDataException(
                    "İlaç JSON dosyası boş.");
            }

            JArray kayitlar = JArray.Parse(json);

            ilaclar = new Dictionary<string, JObject>();

            foreach (JToken token in kayitlar)
            {
                JObject kayit = token as JObject;

                JObject bilgi = kayit == null
                    ? null
                    : kayit["İlaç Bilgisi"] as JObject;

                if (bilgi == null)
                    continue;

                string ad = (string)bilgi["İlaç Adı"];

                if (string.IsNullOrWhiteSpace(ad))
                    continue;

                string anahtar = Normalize(ad);

                if (!string.IsNullOrWhiteSpace(anahtar) &&
                    !ilaclar.ContainsKey(anahtar))
                {
                    ilaclar.Add(anahtar, kayit);
                }
            }

            if (ilaclar.Count == 0)
            {
                throw new InvalidDataException(
                    "JSON içerisinde geçerli ilaç kaydı bulunamadı.");
            }
        }

        public Dictionary<string, string> IlacBilgileriniGetir(
            string ilacAdi)
        {
            Dictionary<string, string> bilgiler =
                new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(ilacAdi))
                return bilgiler;

            JObject kayit = KayitBul(Normalize(ilacAdi));

            if (kayit == null)
                return bilgiler;

            JObject ilac =
                kayit["İlaç Bilgisi"] as JObject;

            JObject satici =
                kayit["Satıcı Bilgisi"] as JObject;

            JObject kategori =
                kayit["Kategori Bilgisi"] as JObject;

            DegerEkle(bilgiler, ilac,
                "İlaç Adı", "İlaç Adı");

            DegerEkle(bilgiler, ilac,
                "Active_Ingredient", "Etken Madde");

            DegerEkle(bilgiler, ilac,
                "Barkod", "Barkod");

            DegerEkle(bilgiler, ilac,
                "ATC Kodu", "ATC Kodu");

            DegerEkle(bilgiler, ilac,
                "Kullanım_Yolu", "Kullanım Yolu");

            DegerEkle(bilgiler, satici,
                "Firma Adı", "Üretici / Firma");

            DegerEkle(bilgiler, satici,
                "Reçete Türü", "Reçete Türü");

            DegerEkle(bilgiler, satici,
                "Durumu", "İlaç Durumu");

            if (kategori != null)
            {
                List<string> kategoriler = new List<string>();

                for (int i = 1; i <= 5; i++)
                {
                    string deger =
                        (string)kategori["Category_" + i];

                    if (!string.IsNullOrWhiteSpace(deger) &&
                        !deger.Equals("Yok",
                            StringComparison.OrdinalIgnoreCase) &&
                        deger != "0")
                    {
                        if (!kategoriler.Contains(deger))
                            kategoriler.Add(deger);
                    }
                }

                if (kategoriler.Count > 0)
                {
                    bilgiler["İlaç Grubu"] =
                        string.Join(" > ", kategoriler);
                }
            }

            return bilgiler;
        }

        public string EtkenMaddeBul(string ilacAdi)
        {
            Dictionary<string, string> bilgiler =
                IlacBilgileriniGetir(ilacAdi);

            string etken;

            return bilgiler.TryGetValue("Etken Madde", out etken)
                ? etken
                : null;
        }

        public bool IlacVarMi(string ilacAdi)
        {
            return KayitBul(Normalize(ilacAdi)) != null;
        }

        public int ToplamIlacSayisi()
        {
            return ilaclar.Count;
        }

        private JObject KayitBul(string anahtar)
        {
            if (string.IsNullOrWhiteSpace(anahtar))
                return null;

            // 1. Önce tam ürün adı eşleşmesi.
            JObject tamKayit;

            if (ilaclar.TryGetValue(anahtar, out tamKayit))
                return tamKayit;

            // 2. Girilen adla başlayan ürünleri bul.
            List<KeyValuePair<string, JObject>> adaylar =
                ilaclar
                    .Where(x => x.Key.StartsWith(
                        anahtar,
                        StringComparison.Ordinal))
                    .ToList();

            if (adaylar.Count == 0)
                return null;

            // 3. Marka adından sonra doğrudan doz gelen
            // ürünleri önceliklendir.
            List<KeyValuePair<string, JObject>> dozAdaylari =
                adaylar.Where(x =>
                {
                    string kalan =
                        x.Key.Substring(anahtar.Length);

                    if (string.IsNullOrWhiteSpace(kalan))
                        return false;

                    return char.IsDigit(kalan[0]);
                }).ToList();

            if (dozAdaylari.Count > 0)
                adaylar = dozAdaylari;

            // 4. Etken maddeleri kontrol et.
            List<KeyValuePair<string, JObject>> bilinenler =
                adaylar.Where(x =>
                {
                    JObject bilgi =
                        x.Value["İlaç Bilgisi"] as JObject;

                    string etken =
                        bilgi == null
                            ? null
                            : (string)bilgi["Active_Ingredient"];

                    return !string.IsNullOrWhiteSpace(etken) &&
                        !etken.Equals(
                            "Etken maddesi bilgisi bulunamadı.",
                            StringComparison.OrdinalIgnoreCase);
                }).ToList();

            if (bilinenler.Count == 0)
                return null;

            // 5. Farklı etken maddeli ürünleri karıştırma.
            List<string> etkenler = bilinenler
                .Select(x =>
                {
                    JObject bilgi =
                        x.Value["İlaç Bilgisi"] as JObject;

                    return Normalize(
                        (string)bilgi["Active_Ingredient"]);
                })
                .Distinct()
                .ToList();

            if (etkenler.Count != 1)
                return null;

            // Aynı etken maddeye sahip birden fazla varyant varsa
            // en kısa ürün adını seç.
            // Bu seçim doz/form farklılıklarını tamamen çözmez;
            // belirsiz aramalarda tam ürün adı tercih edilmelidir.
            return bilinenler
                .OrderBy(x => x.Key.Length)
                .First()
                .Value;
        }

        private void DegerEkle(
            Dictionary<string, string> bilgiler,
            JObject kaynak,
            string alan,
            string baslik)
        {
            if (kaynak == null || kaynak[alan] == null)
                return;

            string deger = kaynak[alan].ToString().Trim();

            if (string.IsNullOrWhiteSpace(deger))
                return;

            if (deger.Equals(
                "Etken maddesi bilgisi bulunamadı.",
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            bilgiler[baslik] = deger;
        }

        private string Normalize(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return "";

            return metin.Trim()
                .ToUpperInvariant()
                .Replace('İ', 'I')
                .Replace('Ş', 'S')
                .Replace('Ğ', 'G')
                .Replace('Ü', 'U')
                .Replace('Ö', 'O')
                .Replace('Ç', 'C')
                .Replace(" ", "")
                .Replace("-", "")
                .Replace("_", "")
                .Replace(".", "")
                .Replace(",", "")
                .Replace("'", "")
                .Replace("/", "")
                .Replace("(", "")
                .Replace(")", "");
        }
    }
}
