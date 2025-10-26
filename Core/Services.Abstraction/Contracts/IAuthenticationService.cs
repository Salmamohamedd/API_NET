using Shared.DTOs.IdentityModule;

namespace Services.Abstraction.Contracts
{
    public interface IAuthenticationService
    {
        // Login => returns UserResultDto [DisplayName, Token, Email] => Take Parameters: [Email, Password]
        Task<UserResultDto> LoginAsync(LoginDto loginDto);
        // Register => returns UserResultDto [DisplayName, Token, Email] => Take Parameters: [Email, Password, PhoneNumber, UserName, DisplayName]
        Task<UserResultDto> RegisterAsync(RegisterDto registerDto);
    }
}
