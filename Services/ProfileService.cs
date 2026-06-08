using SetGameApi.Dtos;
using SetGameApi.Interfaces;

namespace SetGameApi.Services;

public class ProfileService(IUserRepository repository) : IProfileService
{
    public Task<GetUserResponse?> GetUser(int id)
    {
        return repository.GetUser(id);
    }
}