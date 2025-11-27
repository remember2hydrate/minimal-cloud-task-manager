namespace TaskManager.Api.Services
{
    public interface IAuthService
    {
        string GenerateToken(string userId);
    }
}
