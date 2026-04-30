using SetGameApi.Models;

namespace SetGameApi.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}