using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Translator
{
    // Listede görünen dil bilgisi
    public class Dil
    {
        public string Ad { get; }
        public string Kod { get; }

        public Dil(string ad, string kod)
        {
            Ad = ad;
            Kod = kod;
        }

        public override string ToString() => Ad;

        public static List<Dil> Liste() => new List<Dil>
        {
            new Dil("Türkçe", "tr"),
            new Dil("İngilizce", "en"),
            new Dil("Almanca", "de"),
            new Dil("Fransızca", "fr"),
            new Dil("İspanyolca", "es"),
            new Dil("İtalyanca", "it"),
            new Dil("Rusça", "ru"),
            new Dil("Arapça", "ar"),
            new Dil("Japonca", "ja")
        };
    }

    // Kullanıcıya gösterilecek anlaşılır çeviri hatası
    public class CeviriHatasi : Exception
    {
        public CeviriHatasi(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
    }

    // MyMemory API'sine bağlanıp çeviri yapan servis
    public class CeviriServisi
    {
        public const int EnFazlaKarakter = 250;
        private const string Adres = "https://api.mymemory.translated.net/get";

        private static readonly HttpClient istemci = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        public async Task<string> CevirAsync(string metin, string kaynakKod, string hedefKod,
            CancellationToken iptal = default)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new CeviriHatasi("Çevrilecek metni yazın.");

            if (metin.Length > EnFazlaKarakter)
                throw new CeviriHatasi($"Metin en fazla {EnFazlaKarakter} karakter olabilir.");

            if (kaynakKod == hedefKod)
                throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz.");

            string istek = $"{Adres}?q={Uri.EscapeDataString(metin)}" +
                           $"&langpair={Uri.EscapeDataString(kaynakKod + "|" + hedefKod)}";

            try
            {
                using HttpResponseMessage cevap = await istemci.GetAsync(istek, iptal);
                cevap.EnsureSuccessStatusCode();
                string json = await cevap.Content.ReadAsStringAsync(iptal);
                return Cozumle(json);
            }
            catch (HttpRequestException ex)
            {
                throw new CeviriHatasi("Servise ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new CeviriHatasi("Servis zamanında yanıt vermedi. Daha sonra tekrar deneyin.", ex);
            }
            catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
            {
                throw new CeviriHatasi("Servisin cevabı çözümlenemedi.", ex);
            }
        }

        // JSON cevabından çeviri metnini ayıklar
        private static string Cozumle(string json)
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;

            int durum = 200;
            if (kok.TryGetProperty("responseStatus", out JsonElement d))
            {
                durum = d.ValueKind == JsonValueKind.Number
                    ? d.GetInt32()
                    : int.TryParse(d.GetString(), out int sayi) ? sayi : 0;
            }

            if (durum != 200)
            {
                string? detay = kok.TryGetProperty("responseDetails", out JsonElement ayrinti)
                    ? ayrinti.GetString()
                    : null;
                throw new CeviriHatasi("Servis hata döndürdü: " +
                    (string.IsNullOrWhiteSpace(detay) ? durum.ToString() : detay));
            }

            string? ceviri = kok.GetProperty("responseData").GetProperty("translatedText").GetString();
            if (string.IsNullOrWhiteSpace(ceviri))
                throw new CeviriHatasi("Servis çeviri döndürmedi.");

            return WebUtility.HtmlDecode(ceviri);
        }
    }
}