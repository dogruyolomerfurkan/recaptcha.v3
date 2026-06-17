namespace RecaptchaV3Demo.Models;

public class RecaptchaSettings
{
    public string SiteKey { get; set; } = "";
    public string SecretKey { get; set; } = "";
    public double MinScore { get; set; } = 0.5;
    public int TimeoutSeconds { get; set; } = 5;
}
