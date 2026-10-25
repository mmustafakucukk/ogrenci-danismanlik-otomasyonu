using Microsoft.AspNetCore.Identity;

namespace OgrenciDanismanlik.Services;

public class TurkceIdentityHatalari : IdentityErrorDescriber
{
    private static IdentityError Hata(string kod, string aciklama) => new() { Code = kod, Description = aciklama };

    public override IdentityError DefaultError() => Hata(nameof(DefaultError), "Beklenmeyen bir hata oluştu.");
    public override IdentityError DuplicateUserName(string userName) => Hata(nameof(DuplicateUserName), $"'{userName}' e-posta adresi zaten kullanılıyor.");
    public override IdentityError DuplicateEmail(string email) => Hata(nameof(DuplicateEmail), $"'{email}' e-posta adresi zaten kullanılıyor.");
    public override IdentityError InvalidUserName(string? userName) => Hata(nameof(InvalidUserName), $"'{userName}' geçerli bir giriş adı değil.");
    public override IdentityError InvalidEmail(string? email) => Hata(nameof(InvalidEmail), $"'{email}' geçerli bir e-posta adresi değil.");
    public override IdentityError PasswordMismatch() => Hata(nameof(PasswordMismatch), "Mevcut şifre hatalı.");
    public override IdentityError InvalidToken() => Hata(nameof(InvalidToken), "Geçersiz işlem anahtarı.");
    public override IdentityError PasswordTooShort(int length) => Hata(nameof(PasswordTooShort), $"Şifre en az {length} karakter olmalıdır.");
    public override IdentityError PasswordRequiresDigit() => Hata(nameof(PasswordRequiresDigit), "Şifre en az bir rakam içermelidir.");
    public override IdentityError PasswordRequiresLower() => Hata(nameof(PasswordRequiresLower), "Şifre en az bir küçük harf içermelidir.");
    public override IdentityError PasswordRequiresUpper() => Hata(nameof(PasswordRequiresUpper), "Şifre en az bir büyük harf içermelidir.");
    public override IdentityError PasswordRequiresNonAlphanumeric() => Hata(nameof(PasswordRequiresNonAlphanumeric), "Şifre en az bir özel karakter içermelidir.");
    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => Hata(nameof(PasswordRequiresUniqueChars), $"Şifre en az {uniqueChars} farklı karakter içermelidir.");
}
