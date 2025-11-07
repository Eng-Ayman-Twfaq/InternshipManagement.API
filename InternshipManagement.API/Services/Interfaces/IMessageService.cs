using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Messages;
using InternshipManagement.API.Extensions;

namespace InternshipManagement.API.Services.Interfaces
{
    public interface IMessageService
    {
        Task<Message> CreateMessageAsync(CreateMessageDto createDto, ClaimsPrincipal currentUser);
        Task<Message> GetMessageByIdAsync(int messageId, ClaimsPrincipal currentUser);
        Task<List<Message>> GetMessagesForUserAsync(int userId, ClaimsPrincipal currentUser, bool includeRead = false);
        Task<List<Message>> GetMessagesForInternshipAsync(int internshipId, ClaimsPrincipal currentUser);
        Task<bool> MarkMessageAsReadAsync(int messageId, ClaimsPrincipal currentUser);
    }
}