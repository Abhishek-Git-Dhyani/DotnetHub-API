using Dotnethub_DataAccessLayer.Entities;

namespace Dotnethub_BussinessLayer.Interfaces
{
    public interface ITokenService
    {
        string GenerateRegistrationToken(string email);
        string GetToken(Users user);
    }
}
