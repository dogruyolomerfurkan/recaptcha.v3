using System.Text.Json;
using Microsoft.Extensions.Options;
using RecaptchaV3Demo.Models;

namespace RecaptchaV3Demo.Services;

public class TurnstileService : ITurnstileService
{
    private const string VerifyUrl = "https://challenges.cloudflare.com/turnstile/v0/siteverify";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly TurnstileSettings _settings;
    private readonly ILogger<TurnstileService> _logger;

    public TurnstileService(
        IHttpClientFactory httpClientFactory,
        IOptions<TurnstileSettings> options,
        ILogger<TurnstileService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<bool> VerifyAsync(string token)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("Turnstile");

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("secret", _settings.SecretKey),
                new KeyValuePair<string, string>("response", token)
            });

            var response = await client.PostAsync(VerifyUrl, content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<TurnstileVerifyResponse>(json);

            if (result is null)
            {
                _logger.LogError("Turnstile servis yanıtı beklenmeyen formatta döndü.");
                return false;
            }

            if (!result.Success)
            {
                _logger.LogWarning("Turnstile doğrulama başarısız. Hata kodları: {ErrorCodes}",
                    string.Join(", ", result.ErrorCodes ?? []));
                return false;
            }

            _logger.LogInformation("Turnstile doğrulama başarılı.");
            return true;
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Turnstile servis timeout.");
            return false;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Turnstile servisine erişilemiyor (connection refused veya HTTP hatası).");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Turnstile doğrulama sırasında beklenmeyen hata oluştu.");
            return false;
        }
    }
}
