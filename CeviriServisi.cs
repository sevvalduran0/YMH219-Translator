using System.Net.Http;
using System.Text.Json;

namespace YMH219_Translator;

/// <summary>
/// MyMemory (anahtarsız) API'sine bağlanıp çeviri yapan servis sınıfı.
/// Arayüzden bağımsızdır; hata durumunda anlaşılır mesajlı exception fırlatır.
/// </summary>
public class CeviriServisi
{
    private static readonly HttpClient _http = new()
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    private const string BaseUrl = "https://api.mymemory.translated.net/get";

    public async Task<string> CevirAsync(string metin, string kaynakDil, string hedefDil)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new ArgumentException("Lütfen çevrilecek bir metin girin.");

        if (kaynakDil == hedefDil)
            throw new ArgumentException("Kaynak ve hedef dil aynı olamaz.");

        // MyMemory ücretsiz sürümde tek istekte ~500 karaktere izin verir
        if (metin.Length > 500)
            throw new ArgumentException("Metin en fazla 500 karakter olabilir.");

        string url = $"{BaseUrl}?q={Uri.EscapeDataString(metin)}&langpair={kaynakDil}|{hedefDil}";

        try
        {
            using HttpResponseMessage yanit = await _http.GetAsync(url);
            yanit.EnsureSuccessStatusCode();

            string json = await yanit.Content.ReadAsStringAsync();
            return JsonCozumle(json);
        }
        catch (HttpRequestException)
        {
            throw new Exception("İnternet bağlantısı kurulamadı veya servise ulaşılamıyor. Bağlantınızı kontrol edin.");
        }
        catch (TaskCanceledException)
        {
            throw new Exception("İstek zaman aşımına uğradı. Lütfen tekrar deneyin.");
        }
        catch (JsonException)
        {
            throw new Exception("Servisten gelen cevap okunamadı.");
        }
    }

    private static string JsonCozumle(string json)
    {
        using JsonDocument doc = JsonDocument.Parse(json);
        JsonElement kok = doc.RootElement;

        // responseStatus bazen sayı, bazen metin olarak gelir
        int durum = 200;
        if (kok.TryGetProperty("responseStatus", out JsonElement d))
        {
            durum = d.ValueKind == JsonValueKind.Number
                ? d.GetInt32()
                : int.Parse(d.GetString() ?? "200");
        }

        if (durum != 200)
        {
            string detay = kok.TryGetProperty("responseDetails", out JsonElement det)
                ? det.GetString() ?? "" : "";
            throw new Exception($"Servis hata döndürdü ({durum}). {detay}");
        }

        string? ceviri = kok.GetProperty("responseData").GetProperty("translatedText").GetString();

        if (string.IsNullOrEmpty(ceviri))
            throw new Exception("Çeviri bulunamadı.");

        return System.Net.WebUtility.HtmlDecode(ceviri);
    }
}
