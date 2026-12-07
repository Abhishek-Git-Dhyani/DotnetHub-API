namespace Dotnethub_BussinessLayer.Interfaces
{
    public interface IUserService
    {
        Task<TokenDto> UserLogin(LoginDto credintials);
        Task<TokenDto> RegisterUser(RegisterDto registerUser);
        Task SendRegistrationLink(string sendTo);
        Task<DashboardDto> DashboardData();
    }
}