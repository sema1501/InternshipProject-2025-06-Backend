using InternshipBackend.Models;

namespace InternshipBackend.Services
{
    public interface IHelloService
    {
        HelloResponseDto GetHelloMessage();
    }
}