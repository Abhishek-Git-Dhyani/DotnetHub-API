using Dotnethub_BussinessLayer.DTOs;
using Dotnethub_BussinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Dotnethub_API.Controllers
{
    public class AccountController : _BaseController
    {
        private readonly IUserService userService;
        public AccountController(IUserService userService)
        {
            this.userService = userService;
        }

        [HttpPost]
        public async Task<TokenDto> Login(LoginDto credintials)
        {
            var result = await userService.UserLogin(credintials);
            return result;
        }

        [HttpGet]
        public async Task Register([FromQuery] string emailId)
        {
            await userService.SendRegistrationLink(emailId);
        }

        [HttpGet]
        public async Task<DashboardDto> DashboardData()
        {
            var result = await userService.DashboardData();
            return result;
        }
    }
}
