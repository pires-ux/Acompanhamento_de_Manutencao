using Api4;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace AssistenciaApi
{
    public class TokenService
    {
        private readonly IConfiguration _configuration;
        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string GetToken(Cliente cliente)
        {
            var claim = new[] { 
                new Claim(ClaimTypes.Email, cliente.Email),
                new Claim(ClaimTypes.NameIdentifier, cliente.Id.ToString())
            };

            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));


            var credenciais = new SigningCredentials(
                chave,
                SecurityAlgorithms.HmacSha256
            );


            var token = new JwtSecurityToken(
                claims: claim,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credenciais,
                audience: _configuration["Jwt:Audience"],
                issuer: _configuration["Jwt:Issuer"]
            );


            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
