using InternshipBackend.Models;

namespace InternshipBackend.Repositories
{
    public interface IHelloRepository
    {
        HelloResponseDto GetHelloMessage();
    }
}