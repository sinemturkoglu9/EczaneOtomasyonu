
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace EczaneOtomasyonu.Services
{
    public class AiIlacService
    {
        private static readonly HttpClient client = new HttpClient();

        private const string Endpoint =
            "https://api.groq.com/openai/v1/chat/completions";

        private const string Model = "openai/gpt-oss-120b";

        static AiIlacService()
        {
            client.Timeout = TimeSpan.FromSeconds(180);
        }

        // ORTAK AI İSTEK METODU
        private async Task<string> AiCevapAlAsync(string prompt)
        {
            string apiKey =
                Environment.GetEnvironmentVariable("GROQ_API_KEY");

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "GROQ_API_KEY bulunamadı. Windows ortam değişkenini kontrol edin.");
            }

            JObject requestBody = new JObject
            {
                ["model"] = Model,
                ["temperature"] = 0.2,
                ["messages"] = new JArray
                {
                    new JObject
                    {
                        ["role"] = "system",
                        ["content"] =
                            "Türkçe ilaç bilgi asistanısın. " +
                            "Yalnızca geçerli JSON üret. " +
                            "Kaynak bilgilerini doğru aktar. " +
                            "Kaynakta olmayan bilgileri kaynak verisi gibi gösterme. " +
                            "Genel tıbbi bilginden yararlanabilirsin ancak " +
                            "tahminlerini açıkça yapay zekâ tahmini olarak belirt. " +
                            "Kesin olmayan etken maddeyi doğrulanmış bilgi gibi sunma. " +
                            "İlaç isimlerini ve etken maddelerini karıştırma. " +
                            "Kişiye özel teşhis, doz veya tedavi önerme."
                    },
                    new JObject
                    {
                        ["role"] = "user",
                        ["content"] = prompt
                    }
                }
            };

            using (HttpRequestMessage request =
                new HttpRequestMessage(HttpMethod.Post, Endpoint))
            {
                request.Headers.Add("Authorization", "Bearer " + apiKey);

                request.Content = new StringContent(
                    requestBody.ToString(),
                    Encoding.UTF8,
                    "application/json");

                HttpResponseMessage response;

                try
                {
                    response = await client.SendAsync(request);
                }
                catch (TaskCanceledException ex)
                {
                    throw new TimeoutException(
                        "Groq isteği 180 saniye içinde tamamlanamadı.",
                        ex);
                }
                catch (HttpRequestException ex)
                {
                    throw new InvalidOperationException(
                        "Groq bağlantı hatası: " + ex.Message,
                        ex);
                }

                using (response)
                {
                    string responseText =
                        await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new InvalidOperationException(
                            "Groq HTTP " +
                            (int)response.StatusCode +
                            " (" + response.ReasonPhrase + "): " +
                            Kisalt(responseText, 1200));
                    }

                    JObject root = JObject.Parse(responseText);

                    JArray choices = root["choices"] as JArray;

                    if (choices == null || choices.Count == 0)
                    {
                        string hata = root["error"] == null
                            ? responseText
                            : root["error"].ToString();

                        throw new InvalidOperationException(
                            "Groq yanıtında sonuç bulunamadı: " +
                            Kisalt(hata, 1200));
                    }

                    JObject message =
                        choices[0]["message"] as JObject;

                    if (message == null)
                    {
                        throw new InvalidOperationException(
                            "AI yanıtında message alanı bulunamadı.");
                    }

                    string content = (string)message["content"];

                    if (string.IsNullOrWhiteSpace(content))
                    {
                        throw new InvalidOperationException(
                            "AI boş içerik döndürdü.");
                    }

                    content = JsonTemizle(content);

                    try
                    {
                        JObject.Parse(content);
                    }
                    catch
                    {
                        throw new InvalidOperationException(
                            "AI geçerli JSON döndürmedi: " +
                            Kisalt(content, 1200));
                    }

                    return content;
                }
            }
        }

        // JSON TEMİZLEME
        private string JsonTemizle(string content)
        {
            content = content.Trim();

            if (content.StartsWith("```"))
            {
                int ilkSatir = content.IndexOf('\n');
                int sonKod = content.LastIndexOf("```");

                if (ilkSatir >= 0 && sonKod > ilkSatir)
                {
                    content = content.Substring(
                        ilkSatir + 1,
                        sonKod - ilkSatir - 1).Trim();
                }
            }

            int ilkSuslu = content.IndexOf('{');
            int sonSuslu = content.LastIndexOf('}');

            if (ilkSuslu >= 0 && sonSuslu > ilkSuslu)
            {
                content = content.Substring(
                    ilkSuslu,
                    sonSuslu - ilkSuslu + 1);
            }

            return content;
        }

        private string Kisalt(string metin, int uzunluk)
        {
            if (string.IsNullOrEmpty(metin) ||
                metin.Length <= uzunluk)
                return metin;

            return metin.Substring(0, uzunluk) + "...";
        }

        // İNGİLİZCE ETKEN MADDE BULMA
        public async Task<string> IngilizceEtkenMaddeBulAsync(
            string giris)
        {
            if (string.IsNullOrWhiteSpace(giris))
                return null;

            string prompt =
                "Aşağıdaki ilaç veya etken madde adının ABD FDA " +
                "OpenFDA sisteminde kullanılan İngilizce jenerik " +
                "etken madde adını bul.\n" +
                "Birden fazla etken madde varsa hepsini belirt.\n" +
                "Emin değilsen boş değer döndür.\n\n" +
                "{\n\"EnglishName\":\"\"\n}\n\n" +
                "Giriş: " + giris.Trim() +
                "\nYalnızca JSON döndür.";

            string json = await AiCevapAlAsync(prompt);

            JObject obj = JObject.Parse(json);

            return (string)obj["EnglishName"];
        }

        // EKSİK İLAÇ ALANINI TAMAMLAMA
        public async Task<string> EksikIlacAlaniniTamamlaAsync(
            string ilacAdi,
            string alanAdi,
            Dictionary<string, string> mevcutBilgiler)
        {
            StringBuilder bilgiler = new StringBuilder();

            if (mevcutBilgiler != null)
            {
                foreach (KeyValuePair<string, string> bilgi in mevcutBilgiler)
                {
                    if (!string.IsNullOrWhiteSpace(bilgi.Value))
                    {
                        bilgiler.AppendLine(
                            bilgi.Key + ": " + bilgi.Value);
                    }
                }
            }

            string prompt =
                "İlaç adı: " + ilacAdi + "\n\n" +
                "Mevcut bilgiler:\n" + bilgiler.ToString() + "\n\n" +
                "Tamamlanması gereken alan: " + alanAdi + "\n\n" +
                "Bu alanı genel farmakoloji bilginle tamamla. " +
                "Etken madde konusunda emin değilsen kesin bilgi gibi sunma. " +
                "Tahminlerini açıkça yapay zekâ tahmini olarak belirt. " +
                "İlaç hakkında bilgi uydurma. " +
                "Kişiye özel doz veya tedavi önerme.\n\n" +
                "{\n\"Sonuc\":\"\"\n}\n\n" +
                "Yalnızca geçerli JSON döndür.";

            string cevap = await AiCevapAlAsync(prompt);

            JObject json = JObject.Parse(cevap);

            return (string)json["Sonuc"];
        }

        // FDA BİLGİLERİNİ TÜRKÇEYE ÇEVİRME
        public async Task<Dictionary<string, string>>
            IlacBilgileriniTurkceyeCevirAsync(
                Dictionary<string, string> bilgiler)
        {
            Dictionary<string, string> sonuc =
                new Dictionary<string, string>();

            if (bilgiler == null || bilgiler.Count == 0)
                return sonuc;

            StringBuilder metin = new StringBuilder();

            foreach (KeyValuePair<string, string> bilgi in bilgiler)
            {
                metin.AppendLine(
                    bilgi.Key + ": " + bilgi.Value);
            }

            string prompt =
                "Aşağıdaki ilaç bilgilerini Türkçeye çevir.\n\n" +
                metin.ToString() + "\n\n" +
                "Bilgilerin tıbbi anlamını değiştirme. " +
                "Yeni bilgi ekleme veya çıkarma. " +
                "Etken madde isimlerini doğru koru.\n\n" +
                "{\n" +
                "\"Etken Madde\":\"\",\n" +
                "\"Kullanım Amacı\":\"\",\n" +
                "\"Riskli Durumlar\":\"\"\n" +
                "}\n\n" +
                "Yalnızca geçerli JSON döndür.";

            string cevap = await AiCevapAlAsync(prompt);

            JObject json = JObject.Parse(cevap);

            foreach (KeyValuePair<string, string> bilgi in bilgiler)
            {
                JToken token = json[bilgi.Key];

                if (token != null &&
                    !string.IsNullOrWhiteSpace(token.ToString()))
                {
                    sonuc[bilgi.Key] = token.ToString().Trim();
                }
            }

            return sonuc;
        }

        // İLAÇ BİLGİLERİNİ TÜRKÇE AÇIKLAMA
        public async Task<string> IlacBilgileriniTurkceAciklaAsync(
            string ilacAdi,
            Dictionary<string, string> bilgiler)
        {
            StringBuilder kaynak = new StringBuilder();

            if (bilgiler != null)
            {
                foreach (KeyValuePair<string, string> bilgi in bilgiler)
                {
                    if (!string.IsNullOrWhiteSpace(bilgi.Value))
                    {
                        kaynak.AppendLine(
                            bilgi.Key + ": " +
                            Kisalt(bilgi.Value, 1500));
                    }
                }
            }

            string prompt =
                "İlaç adı: " + ilacAdi + "\n\n" +
                "SAĞLANAN VERİLER:\n" +
                kaynak.ToString() + "\n\n" +
                "Bu ilaç için aşağıdaki JSON alanlarını doldur.\n" +
                "Önce sağlanan FDA ve Türkiye verilerini kullan.\n" +
                "FDA alanlarındaki İngilizce metinleri anlamını " +
                "koruyarak Türkçeye çevir.\n" +
                "Kaynakta bulunmayan alanları genel tıbbi bilginle " +
                "tamamlayabilirsin. Bu bilgileri AI genel bilgisi " +
                "olarak belirt.\n" +
                "Etken maddeyi güvenilir biçimde bilmiyorsan tahminini " +
                "kesin bilgi gibi gösterme.\n" +
                "Kullanım yolunu kullanım amacı olarak yazma.\n\n" +
                "{\n" +
                "\"EtkenMadde\":\"\",\n" +
                "\"KullanımAmaci\":\"\",\n" +
                "\"KimlerKullanabilir\":\"\",\n" +
                "\"KullanilmamasiGerekenDurumlar\":\"\",\n" +
                "\"Uyarilar\":\"\",\n" +
                "\"HamilelikBilgisi\":\"\",\n" +
                "\"EmzirmeBilgisi\":\"\",\n" +
                "\"CocuklardaKullanim\":\"\",\n" +
                "\"YaslilardaKullanim\":\"\",\n" +
                "\"Ozet\":\"\",\n" +
                "\"Guvenlik\":\"\",\n" +
                "\"KaynakTuru\":\"\"\n" +
                "}\n\n" +
                "Kurallar:\n" +
                "- Tüm değerler Türkçe olsun.\n" +
                "- Kaynakta bulunan bilgileri değiştirme.\n" +
                "- Kaynakta olmayan bilgiyi FDA veya Türkiye kaynağına atfetme.\n" +
                "- Genel AI bilgisini açıkça belirt.\n" +
                "- Kişiye özel doz veya tedavi önerme.\n" +
                "- Yalnızca JSON döndür.";

            return await AiCevapAlAsync(prompt);
        }

        // İLAÇ ETKİLEŞİMİ AÇIKLAMASI
        public async Task<string> IlacEtkilesiminiTurkceAciklaAsync(
            List<string> ilaclar,
            Dictionary<string, string> kaynakBilgileri)
        {
            StringBuilder metin = new StringBuilder();

            metin.AppendLine("İNCELENEN İLAÇLAR:");

            if (ilaclar != null)
            {
                foreach (string ilac in ilaclar)
                {
                    if (!string.IsNullOrWhiteSpace(ilac))
                    {
                        metin.AppendLine("- " + ilac.Trim());
                    }
                }
            }

            metin.AppendLine();
            metin.AppendLine(
                "RESMÎ KAYNAKLARDAN ELDE EDİLEN BİLGİLER:");

            if (kaynakBilgileri != null)
            {
                foreach (KeyValuePair<string, string> bilgi in kaynakBilgileri)
                {
                    if (!string.IsNullOrWhiteSpace(bilgi.Value))
                    {
                        metin.AppendLine(
                            bilgi.Key + ": " +
                            Kisalt(bilgi.Value, 1200));
                    }
                }
            }

            string prompt =
                "Aşağıdaki ilaçlar arasında olası ilaç etkileşimlerini değerlendir.\n\n" +
                metin.ToString() + "\n\n" +
                "ÖNEMLİ KURALLAR:\n" +
                "1. Her ilacı ayrı ayrı değerlendir.\n" +
                "2. FDA ve Türkiye kaynaklarındaki bilgileri öncelikle kullan.\n" +
                "3. Etken madde bulunamadıysa olası etken maddeyi " +
                "tahmin edebilirsin; tahmin olduğunu açıkça belirt.\n" +
                "4. Emin olmadığın bilgiyi kesin bilgi gibi sunma.\n" +
                "5. İlaç isimlerini ve etken maddelerini karıştırma.\n" +
                "6. Bilinen etkileşimleri ve olası mekanizmayı açıkla.\n" +
                "7. Kaynakta olmayan değerlendirmeleri AI bilgisi olarak belirt.\n" +
                "8. Etkileşim bulunamadıysa birlikte kullanımın güvenli " +
                "olduğunu iddia etme.\n" +
                "9. Yan etkiler ile ilaç etkileşimlerini ayır.\n" +
                "10. Kişiye özel doz veya tedavi önerme.\n" +
                "11. Sonuçların eczacı veya doktor tarafından doğrulanması " +
                "gerektiğini belirt.\n\n" +
                "{\n" +
                "\"EtkenMaddeler\":\"\",\n" +
                "\"EtkilesimSonuclari\":\"\",\n" +
                "\"YanEtki\":\"\",\n" +
                "\"Risk\":\"\",\n" +
                "\"Guvenlik\":\"\",\n" +
                "\"Ozet\":\"\"\n" +
                "}\n\n" +
                "Yalnızca geçerli JSON döndür.";

            return await AiCevapAlAsync(prompt);
        }
    }
}
