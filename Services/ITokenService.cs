using AmazonApi.Models;

namespace AmazonApi.Services
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}