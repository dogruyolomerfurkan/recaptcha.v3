using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RecaptchaV3Demo.Models;
using RecaptchaV3Demo.Services;

namespace RecaptchaV3Demo.Controllers;

public class RegisterController : Controller
{
    private readonly IRecaptchaService _recaptchaService;
    private readonly RecaptchaSettings _settings;
    private readonly ILogger<RegisterController> _logger;

    public RegisterController(
        IRecaptchaService recaptchaService,
        IOptions<RecaptchaSettings> options,
        ILogger<RegisterController> logger)
    {
        _recaptchaService = recaptchaService;
        _settings = options.Value;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        ViewData["SiteKey"] = _settings.SiteKey;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(RegisterRequest model)
    {
        ViewData["SiteKey"] = _settings.SiteKey;

        if (!ModelState.IsValid)
            return View(model);

        var captchaOk = await _recaptchaService.VerifyAsync(model.CaptchaToken);
        if (!captchaOk)
        {
            ModelState.AddModelError(string.Empty, "Captcha doğrulaması başarısız.");
            return View(model);
        }

        // Mock kullanıcı oluşturma — gerçek projede DB kaydı yapılır
        _logger.LogInformation("Kullanıcı başarıyla oluşturuldu. Email: {Email}", model.Email);

        TempData["SuccessMessage"] = $"Kayıt başarılı! Hoş geldiniz, {model.Name}.";
        return RedirectToAction(nameof(Index));
    }
}
