using SetGameApi.Data;
using SetGameApi.Interfaces;
using SetGameApi.Repositories;

namespace SetGameApi.Services;

public class LoginService(IUserRepository repository, ITokenService tokenService) : ILoginService
{
    public async Task<string?> LoginAsync(string username, string password)
    {
        var user = await repository.GetByUsernameAsync(username);
        
        if (user == null)
            return  null;
        
        if (user.Password != password)
            return  null;
        
        return tokenService.GenerateToken(user);
    }
}