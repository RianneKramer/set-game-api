using Microsoft.EntityFrameworkCore;
using SetGameApi.Data;
using SetGameApi.Dtos;
using SetGameApi.Interfaces;

namespace SetGameApi.Services;

public class ProfileService(SetGameDbContext context) : IProfileService
{
    public Task<GetUserResponse?> GetUser(int id)
    {
        var user = context.Users.Where(u => u.Id == id)
            .Select(s => new GetUserResponse
            {
                Username = s.Username,
            }).FirstOrDefaultAsync();
        return user;
    }
}