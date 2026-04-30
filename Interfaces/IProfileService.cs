using SetGameApi.Dtos;

namespace SetGameApi.Interfaces;

public interface IProfileService
{
    public Task<GetUserResponse?> GetUser(int id);
}