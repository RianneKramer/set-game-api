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
        var user = context.Users.SingleOrDefault(u => u.Username == username && u.Password == password);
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

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("a-string-secret-at-least-256-bits-long"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "SetGameApi",
            audience: "SetGameClient",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}