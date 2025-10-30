namespace AirlinesMVC.Services
{
    public interface IAuthService
    {
        Task<string?> GetTokenAsync();
    }
}
