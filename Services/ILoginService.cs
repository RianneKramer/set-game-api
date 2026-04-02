namespace SetGameApi.Services;

public interface ILoginService
{
    public bool ValidateCredentials(string username, string password);
    public string GenerateToken(string username);
}