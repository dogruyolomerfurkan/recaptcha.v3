namespace RecaptchaV3Demo.Services;

public interface IRecaptchaService
{
    Task<bool> VerifyAsync(string token);
}
