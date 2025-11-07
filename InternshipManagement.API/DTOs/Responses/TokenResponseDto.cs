using System;

namespace InternshipManagement.API.DTOs.Requests.Auth
{
    public class TokenResponseDto
    {
        public string AccessToken { get; set; }
        public DateTime Expiration { get; set; }
        public string TokenType { get; set; } = "Bearer";
        public string UserType { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
    }
}