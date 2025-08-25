using InternshipBackend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InternshipBackend.Services
{
    public interface IFeedbackService
    {
        Task<Feedback> AddFeedbackAsync(Feedback feedback);
        Task<List<Feedback>> GetAllFeedbacksAsync();
        Task<List<Feedback>> GetFeedbacksByUserIdAsync(int userId);
        Task SendFeedbackToTelegramAsync(Feedback feedback);
    }
}