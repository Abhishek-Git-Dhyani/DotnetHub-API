using Dotnethub_BussinessLayer.OptionSnapshots;
using Dotnethub_DataAccessLayer.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Dotnethub_BussinessLayer.Services
{
    public class TokenService : ITokenService
    {
        private readonly JwtSetting _setting;
        private readonly SymmetricSecurityKey _key;
        public TokenService(IOptionsSnapshot<JwtSetting> option)
        {
            _setting = option.Value;
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_setting.Secret));
        }
        public string GetToken(Users user)
        {
            List<Claim> claims = new List<Claim>()
            {
                new Claim(TokenClaimsModel.Username, user.UserName),
                new Claim(TokenClaimsModel.Email, user.Email),
                new Claim(TokenClaimsModel.RoleType, user.UserType.ToString())
            };

            var credintials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256Signature);

            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = credintials
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
        public string GenerateRegistrationToken(string email)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Email, email),
                    new Claim("purpose","signup")
                }),
                Expires = DateTime.UtcNow.AddMinutes(5),
                SigningCredentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
        private struct TokenClaimsModel
        {
            public const string Username = "UserName";
            public const string Email = "Email";
            public const string RoleType = "RoleType";
        }
    }
}
