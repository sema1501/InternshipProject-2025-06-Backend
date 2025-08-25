using InternshipBackend.Models;
using InternshipBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace InternshipBackend.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly AppDbContext _context;
        private readonly ITelegramService _telegramService;

        public FeedbackService(AppDbContext context, ITelegramService telegramService)
        {
            _context = context;
            _telegramService = telegramService;
        }

        public async Task<Feedback> AddFeedbackAsync(Feedback feedback)
        {
            feedback.CreatedAt = DateTime.UtcNow;
            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();
            return feedback;
        }

    public async Task<List<Feedback>> GetAllFeedbacksAsync()
        {
            return await _context.Feedbacks.OrderByDescending(f => f.CreatedAt).ToListAsync();
        }

        public async Task<List<Feedback>> GetFeedbacksByUserIdAsync(int userId)
        {
            return await _context.Feedbacks
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task SendFeedbackToTelegramAsync(Feedback feedback)
        {
            var user = string.IsNullOrEmpty(feedback.Username) ? "Anonim" : feedback.Username;
            var msg = $"Yeni Feedback!\nKullanıcı: {user}\nMesaj: {feedback.Message}";
            await _telegramService.SendMessageAsync(msg);
        }
    }
}