using Dotnethub_BussinessLayer.Interfaces;
using Dotnethub_DataAccessLayer.Entities.ValueObjects;
using Dotnethub_DataAccessLayer.Enums;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace Dotnethub_BussinessLayer.Services
{
    public class UserService(IUnitOfWork _uow, ITokenService tokenService, INotification<MailAddress> notification, IConfiguration configuration) : IUserService
    {
        public async Task<TokenDto> UserLogin(LoginDto credintials)
        {
            var user = await _uow.User.GetUserByName(credintials.UserName);

            if (user is null)
                throw new ArgumentNullException("User is not present");

            using var hmac = new HMACSHA512(user.PasswordSalt);

            byte[] computedPassword = hmac.ComputeHash(Encoding.UTF8.GetBytes(credintials.Password));

            if (!computedPassword.SequenceEqual(user.Password))
                throw new Exception("Invalid Password");

            return new TokenDto
            {
                WebToken = tokenService.GetToken(user)
            };
        }
        public Task<TokenDto> RegisterUser(RegisterDto registerUser)
        {
            throw new NotImplementedException();
        }
        public async Task SendRegistrationLink(string sendTo)
        {
            var token = tokenService.GenerateRegistrationToken(sendTo);

            var registrationLink = $"{configuration.GetSection("BaseUrl")}/SignUp?token={Uri.EscapeDataString(token)}";

            await notification.Notify(new MailAddress()
            {
                EmailToId = sendTo,
                EmailToName = sendTo,
                EmailSubject = "Registration Link",
                EmailBody = registrationLink
            });
        }
        public async Task<DashboardDto> DashboardData()
        {
            var users = await _uow.User.GetAll();
            DashboardDto data = new DashboardDto()
            {
                BlogsCount = _uow.Blogs.GetAll().Result.Count(),
                CourseCount = _uow.Course.GetAll().Result.Count(),
                AuthorCount = users.Count(x => x.UserType == UserType.Authors),
                UsersCount = users.Count(x => x.UserType == UserType.RegisteredUser)
            };

            return data;
        }
    }
}
