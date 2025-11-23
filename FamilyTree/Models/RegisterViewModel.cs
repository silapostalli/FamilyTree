using System.ComponentModel.DataAnnotations;

namespace FamilyTree.Models
{
    // Kayıt (Register) formu için kullanılan veri taşıyıcı model (ViewModel)
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Kullanıcı adı gerekli.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3 ile 50 karakter arasında olmalıdır.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "E-posta adresi gerekli.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Ad gerekli.")]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Soyad gerekli.")]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Kimlik Numarası gerekli.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "Kimlik Numarası 11 haneli olmalıdır.")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Kimlik Numarası sadece rakamlardan oluşmalıdır.")]
        public string IDNumber { get; set; }

        [Required(ErrorMessage = "Şifre gerekli.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifreniz en az 6 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        // Compare: Şifre ile ConfirmPassword alanının eşleşmesini zorunlu kılar.
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Şifre ve onay şifresi eşleşmiyor.")]
        public string ConfirmPassword { get; set; }
    }
}