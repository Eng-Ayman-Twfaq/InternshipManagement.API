using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Messages
{
    public class CreateMessageDto
    {
        [Required(ErrorMessage = "مستلم الرسالة مطلوب")]
        public int ReceiverId { get; set; }

        [Required(ErrorMessage = "مشرف الموقع مطلوب")]
        public int? InternshipId { get; set; }

        [StringLength(200, ErrorMessage = "موضوع الرسالة لا يمكن أن يزيد عن 200 حرف")]
        public string MessageSubject { get; set; }

        [Required(ErrorMessage = "محتوى الرسالة مطلوب")]
        public string MessageBody { get; set; }

        public bool IsImportant { get; set; }
        public int? ParentMessageId { get; set; }
    }
}