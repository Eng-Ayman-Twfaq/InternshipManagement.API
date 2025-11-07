using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Auth
{
    public class RegisterRequestDto
    {
        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        public string Email { get; set; }

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "كلمة المرور يجب أن تكون بين 8 و 100 حرف")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", 
            ErrorMessage = "كلمة المرور يجب أن تحتوي على حرف كبير، حرف صغير، ورقم على الأقل")]
        public string Password { get; set; }

        [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
        [Compare("Password", ErrorMessage = "كلمة المرور وتأكيد كلمة المرور غير متطابقين")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "الاسم الأول مطلوب")]
        [StringLength(100, ErrorMessage = "الاسم الأول لا يمكن أن يزيد عن 100 حرف")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "اسم العائلة مطلوب")]
        [StringLength(100, ErrorMessage = "اسم العائلة لا يمكن أن يزيد عن 100 حرف")]
        public string LastName { get; set; }

        [Phone(ErrorMessage = "صيغة رقم الهاتف غير صحيحة")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "نوع المستخدم مطلوب")]
        [RegularExpression("^(student|teacher|supervisor|admin)$", ErrorMessage = "نوع المستخدم غير صالح")]
        public string UserType { get; set; }
    }
}