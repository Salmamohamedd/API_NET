using Domain.Entities.IdentityModule;
using Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Services.Abstraction.Contracts;
using Shared.DTOs.IdentityModule;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Services.Implementations
{
    public class AuthenticationService(UserManager<User> _userManager) : IAuthenticationService
    {
        public async Task<UserResultDto> LoginAsync(LoginDto loginDto)
        {
            // Email already exists? accepted
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if(user is null) throw new UnauthorizedException("Invalid email or password");  
            // check password
            var result = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if(!result) throw new UnauthorizedException("Invalid email or password");
            return new UserResultDto(user.DisplayName, await CreateTokenAsync(user), user.Email);
        }

        public async Task<UserResultDto> RegisterAsync(RegisterDto registerDto)
        {
            var user = new User
            {
                DisplayName = registerDto.DisplayName,
                Email = registerDto.Email,
                UserName = registerDto.UserName,
                PhoneNumber = registerDto.PhoneNumber
            };
            var result = await _userManager.CreateAsync(user, registerDto.Password);
            // validate
            if(!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new ValidationException(errors);
            }
            return new UserResultDto(user.DisplayName, await CreateTokenAsync(user), user.Email);
        }

        // Token => encrypted string => function returns string
        // helper method
        private async Task<string> CreateTokenAsync(User user)
        {
            // claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.DisplayName),
                new Claim(ClaimTypes.Email, user.Email)
            };
            var roles = await _userManager.GetRolesAsync(user);
            foreach(var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            // secret key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("da9251b5afe1cead4ec6c9b6c769fd64fa354f5392148ff3bb3534ea3abda75d"));
            // algorithm
            var signInCreds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            // now create token
            var token = new JwtSecurityToken(issuer: "https://localhost:7193", audience: "AngularProject"
                , claims: claims, expires: DateTime.UtcNow.AddDays(30), signingCredentials: signInCreds);
            // WriteToken [Object member method] => JwtSecurityTokenHandler
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
