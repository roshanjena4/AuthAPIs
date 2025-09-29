using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using crud.Models;
using Microsoft.IdentityModel.Tokens;

namespace crud.Helper
{
    public class JwtToken
    {

        private readonly IConfiguration _config;
        public JwtToken(IConfiguration config)
        {
            _config = config;
        }
        public string GenerateJSONWebToken(SignInModel Model)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, Model.Password),
                new Claim(JwtRegisteredClaimNames.Email, Model.Email),

            };

            var token = new JwtSecurityToken(_config["Jwt:Issuer"],
                _config["Jwt:Issuer"],
                claims,
                expires: DateTime.Now.AddMinutes(120),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
