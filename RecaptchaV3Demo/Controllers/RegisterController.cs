using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RecaptchaV3Demo.Models;
using RecaptchaV3Demo.Services;
using System.Runtime.ConstrainedExecution;

namespace RecaptchaV3Demo.Controllers;
/// <summary>
/// Senaryo	SiteKey	SecretKey
///Her zaman geçer ✅	1x00000000000000000000AA	1x0000000000000000000000000000000AA
///Backend doğrulama başarısız ❌	1x00000000000000000000AA	2x0000000000000000000000000000000AA
///Frontend widget engeller ❌	2x00000000000000000000AB	1x0000000000000000000000000000000AA
///Token zaten kullanılmış ❌	1x00000000000000000000AA	3x0000000000000000000000000000000AA
/// </summary>
public class RegisterController : Controller
{
    private readonly ITurnstileService _turnstileService;
    private readonly TurnstileSettings _settings;
    private readonly ILogger<RegisterController> _logger;

    public RegisterController(
        ITurnstileService turnstileService,
        IOptions<TurnstileSettings> options,
        ILogger<RegisterController> logger)
    {
        _turnstileService = turnstileService;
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

        var captchaOk = await _turnstileService.VerifyAsync(model.CaptchaToken);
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
