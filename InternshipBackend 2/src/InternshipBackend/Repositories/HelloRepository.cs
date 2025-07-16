using InternshipBackend.Models;

namespace InternshipBackend.Repositories
{
    public class HelloRepository : IHelloRepository
    {
        public HelloResponseDto GetHelloMessage()
        {
            return new HelloResponseDto
            {
                Message = "Internship 2025 | Backend"
            };
        }
    }
}