using MatShop.Application.DTO.Users;
using MatShop.Application.Utilities;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Application.Services.Users;

public interface IUserService
{
    // Queries
    Task<OperationResult<UserDto>> GetUserByNumber(string number);
    Task<OperationResult<UserDto>> GetUserById(Guid uid);
    Task<OperationResult<List<UserDto>>> GetUsers();
    Task<OperationResult<AddressDto>> GetAddressById(Guid uid, Guid id);
    Task<OperationResult<List<AddressDto>>> GetAddresses(Guid uid);

    // Actions
    Task<OperationResult<AuthResponseDto>> Register(RegisterDto dto);
    Task<OperationResult<AuthResponseDto>> LoginByPassword(LoginByPasswordDto dto);
    Task<OperationResult> ForgetPassword(PhoneNumber dto);
    Task<OperationResult> ResetPassword(Guid uid, ResetPasswordDto dto);
    Task<OperationResult> SendPhoneVerifyCode(Guid uid);
    Task<OperationResult> VerifyPhoneNumber(Guid uid, string code);

    // Address Actions
    Task<OperationResult<AddressDto>> AddAddress(Guid userId, AddAddressDto dto);
    Task<OperationResult> EditAddress(Guid userId, Guid aid, UpdateAddressDto dto);
    Task<OperationResult> DeleteAddress(Guid userId, Guid addressId);

    // JWT
    Task<OperationResult<AuthResponseDto>> RefreshTokenAsync(string refreshToken);
    Task<OperationResult> RevokeTokenAsync(Guid userId);
}
