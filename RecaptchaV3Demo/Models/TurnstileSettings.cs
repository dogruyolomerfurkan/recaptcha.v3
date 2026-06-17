namespace RecaptchaV3Demo.Models;

public class TurnstileSettings
{
    public string SiteKey { get; set; } = "";
    public string SecretKey { get; set; } = "";
    public int TimeoutSeconds { get; set; } = 5;
}
