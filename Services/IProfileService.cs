using SetGameApi.Dtos;

namespace SetGameApi.Services;

public interface IProfileService
{
    public Task<GetUserResponse?> GetUser(int id);
}