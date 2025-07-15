using InternshipBackend.Models;
using InternshipBackend.Repositories;

namespace InternshipBackend.Services
{
    public class HelloService : IHelloService
    {
        private readonly IHelloRepository _helloRepository;

        public HelloService(IHelloRepository helloRepository)
        {
            _helloRepository = helloRepository;
        }

        public HelloResponseDto GetHelloMessage()
        {
            return _helloRepository.GetHelloMessage();
        }
    }
}