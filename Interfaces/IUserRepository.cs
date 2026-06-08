using SetGameApi.Dtos;
using SetGameApi.Models;

namespace SetGameApi.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<GetUserResponse?> GetUser(int id);
}