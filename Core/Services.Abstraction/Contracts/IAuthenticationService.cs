using Shared.DTOs.IdentityModule;
using Shared.DTOs.OrderModule;

namespace Services.Abstraction.Contracts
{
    public interface IAuthenticationService
    {
        // Login => returns UserResultDto [DisplayName, Token, Email] => Take Parameters: [Email, Password]
        Task<UserResultDto> LoginAsync(LoginDto loginDto);
        // Register => returns UserResultDto [DisplayName, Token, Email] => Take Parameters: [Email, Password, PhoneNumber, UserName, DisplayName]
        Task<UserResultDto> RegisterAsync(RegisterDto registerDto);
        // Get Current User
        Task<UserResultDto> GetCurrentUserAsync(string userEmail);
        // Check if Email Exists
        Task<bool> CheckEmailExistAsync(string userEmail);
        // Get Address
        Task<AddressDto> GetUserAddressAsync(string userEmail);
        // Update Address
        Task<AddressDto> UpdateUserAddressAsync(string userEmail, AddressDto addressDto);
    }
}
