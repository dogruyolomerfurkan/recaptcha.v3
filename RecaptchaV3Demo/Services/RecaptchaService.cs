using System.Text.Json;
using Microsoft.Extensions.Options;
using RecaptchaV3Demo.Models;

namespace RecaptchaV3Demo.Services;

public class RecaptchaService : IRecaptchaService
{
    private const string VerifyUrl = "https://www.google.com/recaptcha/api/siteverify";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly RecaptchaSettings _settings;
    private readonly ILogger<RecaptchaService> _logger;

    public RecaptchaService(
        IHttpClientFactory httpClientFactory,
        IOptions<RecaptchaSettings> options,
        ILogger<RecaptchaService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<bool> VerifyAsync(string token)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("Recaptcha");

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("secret", _settings.SecretKey),
                new KeyValuePair<string, string>("response", token)
            });

            var response = await client.PostAsync(VerifyUrl, content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<RecaptchaVerifyResponse>(json);

            if (result is null)
            {
                _logger.LogError("reCAPTCHA servis yanıtı beklenmeyen formatta döndü.");
                return false;
            }

            if (!result.Success)
            {
                _logger.LogWarning("reCAPTCHA doğrulama başarısız. Hata kodları: {ErrorCodes}",
                    string.Join(", ", result.ErrorCodes ?? []));
                return false;
            }

            if (result.Score < _settings.MinScore)
            {
                _logger.LogWarning("reCAPTCHA skoru yetersiz. Score: {Score}, MinScore: {MinScore}",
                    result.Score, _settings.MinScore);
                return false;
            }

            _logger.LogInformation("reCAPTCHA doğrulama başarılı. Score: {Score}", result.Score);
            return true;
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "reCAPTCHA servis timeout. Token: {Token}", token[..Math.Min(10, token.Length)]);
            return false;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "reCAPTCHA servisine erişilemiyor (connection refused veya HTTP hatası).");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "reCAPTCHA doğrulama sırasında beklenmeyen hata oluştu.");
            return false;
        }
    }
}
