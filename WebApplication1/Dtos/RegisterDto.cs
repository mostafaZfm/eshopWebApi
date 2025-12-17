using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "ایمیل اجباری است")]
        [EmailAddress(ErrorMessage = "فرمت ایمیل نامعتبر است")]
        [StringLength(100, ErrorMessage = "ایمیل نمی‌تواند بیشتر از 100 کاراکتر باشد")]
        public string Email { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "نام کاربری نمی‌تواند بیشتر از 50 کاراکتر باشد")]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "نام کاربری فقط می‌تواند شامل حروف انگلیسی، اعداد و زیرخط باشد")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "رمز عبور اجباری است")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "رمز عبور باید بین 6 تا 100 کاراکتر باشد")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "تکرار رمز عبور اجباری است")]
        [Compare("Password", ErrorMessage = "رمز عبور و تکرار آن یکسان نیستند")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Phone(ErrorMessage = "فرمت شماره تلفن نامعتبر است")]
        [StringLength(20, ErrorMessage = "شماره تلفن نمی‌تواند بیشتر از 20 کاراکتر باشد")]
        public string? PhoneNumber { get; set; }

        [StringLength(50, ErrorMessage = "نام نمی‌تواند بیشتر از 50 کاراکتر باشد")]
        public string? FirstName { get; set; }

        [StringLength(50, ErrorMessage = "نام خانوادگی نمی‌تواند بیشتر از 50 کاراکتر باشد")]
        public string? LastName { get; set; }
    }
}
