using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SetGameApi.Data;

namespace SetGameApi.Services;

public class LoginService(SetGameDbContext context) : ILoginService
{
    public bool ValidateCredentials(string username, string password)
    {
        var user = context.Users.SingleOrDefault(x => x.Username == username)?.Password;
        return user != null;
    }

    public string GenerateToken(string username)
    {
        var userId = context.Users.SingleOrDefault(x => x.Username == username)?.Id;
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Sub, username),
            new("UserId", userId.ToString()!),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("The-Super-Secret-Key-That-Needs-To-Be-Longer"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "http://localhost:5002",
            audience: "http://localhost:5002",
            claims: claims,
            expires: DateTime.Now.AddMinutes(30),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}