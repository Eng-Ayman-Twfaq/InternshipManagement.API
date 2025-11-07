using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Settings
{
    public class UpdateSettingDto
    {
        [Required(ErrorMessage = "مفتاح الإعداد مطلوب")]
        [StringLength(100, ErrorMessage = "مفتاح الإعداد لا يمكن أن يزيد عن 100 حرف")]
        public string SettingKey { get; set; }

        [Required(ErrorMessage = "قيمة الإعداد مطلوبة")]
        public string SettingValue { get; set; }

        [RegularExpression("^(string|integer|boolean|json)$", ErrorMessage = "نوع البيانات غير صالح")]
        public string DataType { get; set; } = "string";

        public bool IsPublic { get; set; }
        public string SettingDescription { get; set; }
    }
}