using Microsoft.EntityFrameworkCore;
using SetGameApi.Data;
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
}