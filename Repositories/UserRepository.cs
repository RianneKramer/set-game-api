using Microsoft.EntityFrameworkCore;
using SetGameApi.Data;
using SetGameApi.Dtos;
using SetGameApi.Interfaces;
using SetGameApi.Models;

namespace SetGameApi.Repositories;

public class UserRepository(SetGameDbContext context) : IUserRepository
{
    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await context.Users
            .SingleOrDefaultAsync(u => u.Username == username);
    }

    public async Task<GetUserResponse?> GetUser(int id)
    {
        return await context.Users.Where(u => u.Id == id)
            .Select(s => new GetUserResponse
            {
                Username = s.Username,
            }).FirstOrDefaultAsync();
    }
}