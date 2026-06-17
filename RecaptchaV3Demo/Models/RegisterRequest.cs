using System.ComponentModel.DataAnnotations;

namespace RecaptchaV3Demo.Models;

public class RegisterRequest
{
    [Required(ErrorMessage = "Lütfen gerekli alanları doldurunuz!")]
    [Display(Name = "Ad Soyad")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Lütfen gerekli alanları doldurunuz!")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Lütfen gerekli alanları doldurunuz!")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Lütfen gerekli alanları doldurunuz!")]
    public string CaptchaToken { get; set; } = "";
}
