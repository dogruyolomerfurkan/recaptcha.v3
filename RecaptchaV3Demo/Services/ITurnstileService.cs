namespace RecaptchaV3Demo.Services;

public interface ITurnstileService
{
    Task<bool> VerifyAsync(string token);
}
