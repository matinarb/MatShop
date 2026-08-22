using System.Security.Cryptography;
using MatShop.Application.DTO.Users;
using MatShop.Application.Mappers;
using MatShop.Application.Services.Jwt;
using MatShop.Application.Utilities;
using MatShop.Domain.Repository;
using MatShop.Domain.Shared.ValueObject;
using MatShop.Domain.UserAgg;

namespace MatShop.Application.Services.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public UserService(IUserRepository userRepository, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }


    public async Task<OperationResult<UserDto>> GetUserByNumber(string number)
    {
        var user = await _userRepository.GetbyNumber(number);

        if (user == null)
            return OperationResult<UserDto>.NotFound();

        return OperationResult<UserDto>.Success(UserMapper.MapTo(user));
    }

    public async Task<OperationResult<UserDto>> GetUserById(Guid uid)
    {
        var user = await _userRepository.GetById(uid);
        if (user == null)
            return OperationResult<UserDto>.NotFound();

        return OperationResult<UserDto>.Success(UserMapper.MapTo(user));
    }

    public async Task<OperationResult<List<UserDto>>> GetUsers()
    {
        var users = await _userRepository.GetUsers();
        return OperationResult<List<UserDto>>.Success(users.Select(UserMapper.MapTo).ToList());
    }

    public async Task<OperationResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        var exists = await _userRepository.IsExist(dto.PhoneNumber.Phone);
        if (exists)
            return OperationResult<AuthResponseDto>.Error("کاربری با این شماره تلفن وجود دارد");

        var passwordHash = dto.Password.HashPassword();

        var user = UserMapper.MapTo(dto, passwordHash);

        user.Role = UserRole.Client;

        var result = await _userRepository.Add(user);
        await _userRepository.SaveChange();

        var response = await GenerateAuthResponse(result);

        return OperationResult<AuthResponseDto>.Success(response);
    }



    public async Task<OperationResult<AuthResponseDto>> LoginByPassword(LoginByPasswordDto dto)
    {
        var user = await _userRepository.GetbyNumber(dto.PhoneNumber);

        if (user == null)
            return OperationResult<AuthResponseDto>.Error();


        if (!dto.Password.VerifyPassword(user.PasswordHash))
            return OperationResult<AuthResponseDto>.Error();

        var response = await GenerateAuthResponse(user);

        return OperationResult<AuthResponseDto>.Success(response);
    }

    public async Task<OperationResult<AuthResponseDto>> RefreshTokenAsync(string refreshToken)
    {
        var user = await _userRepository.GetbyRefreshToken(refreshToken.HashRefreshToken());

        if (user == null ||
            user.RefreshTokenExpiry == null ||
            user.RefreshTokenExpiry <= DateTime.UtcNow)
            return OperationResult<AuthResponseDto>.Error();

        var response = await GenerateAuthResponse(user);

        return OperationResult<AuthResponseDto>.Success(response);
    }

    public async Task<OperationResult> RevokeTokenAsync(Guid userId)
    {
        var user = await _userRepository.GetById(userId);
        if (user == null) return OperationResult.NotFound();

        user.RefreshToken = null;
        user.RefreshTokenExpiry = null;
        await _userRepository.Update(user);
        await _userRepository.SaveChange();
        return OperationResult.Success();
    }


    public async Task<OperationResult> ForgetPassword(PhoneNumber dto)
    {
        var user = await _userRepository.GetbyNumber(dto.Phone);
        if (user == null)
            return OperationResult.NotFound();

        user.VerifyCode = GenerateVerifyCode();
        user.VerifyCodeExpiresAt = DateTime.UtcNow.AddMinutes(5);

        await _userRepository.Update(user);
        await _userRepository.SaveChange();

        // await _smsService.SendSms(user.PhoneNumber.Phone, user.VerifyCode);

        return OperationResult.Success();
    }

    public async Task<OperationResult> ResetPassword(Guid uid, ResetPasswordDto dto)
    {
        var user = await _userRepository.GetById(uid);
        if (user == null)
            return OperationResult.NotFound();

        if (user.VerifyCode != dto.Code || user.VerifyCodeExpiresAt < DateTime.UtcNow)
        {
            return OperationResult.Error("کد وارد شده صحیح نیست");
        }

        user.PasswordHash = dto.Password.HashPassword();
        user.VerifyCode = null;
        user.VerifyCodeExpiresAt = null;

        await _userRepository.Update(user);
        await _userRepository.SaveChange();

        return OperationResult.Success();
    }

    public async Task<OperationResult> SendPhoneVerifyCode(Guid uid)
    {
        var user = await _userRepository.GetById(uid);
        if (user == null)
            return OperationResult.NotFound();

        if (user.IsVerified)
            return OperationResult.Error();

        user.VerifyCode = GenerateVerifyCode();
        user.VerifyCodeExpiresAt = DateTime.UtcNow.AddMinutes(5);

        await _userRepository.Update(user);
        await _userRepository.SaveChange();

        // ارسال پیامک (فرض می‌کنیم یک سرویس ارسال پیامک وجود دارد)
        // await _smsService.SendSms(user.PhoneNumber.Phone, user.VerifyCode);

        return OperationResult.Success();
    }

    public async Task<OperationResult> VerifyPhoneNumber(Guid uid, string code)
    {
        var user = await _userRepository.GetById(uid);
        if (user == null)
            return OperationResult.NotFound();

        if (user.VerifyCode != code || user.VerifyCodeExpiresAt < DateTime.UtcNow)
        {
            return OperationResult.Error("Invalid verification code");
        }

        user.IsVerified = true;
        user.VerifyCode = null;
        user.VerifyCodeExpiresAt = null;

        await _userRepository.Update(user);
        await _userRepository.SaveChange();

        return OperationResult.Success();
    }

    public async Task<OperationResult<AddressDto>> GetAddressById(Guid uid, Guid id)
    {
        var address = await _userRepository.GetAddressById(id);
        if (address == null || address.UserId != uid)
            return OperationResult<AddressDto>.NotFound();

        return OperationResult<AddressDto>.Success(UserMapper.MapTo(address));
    }

    public async Task<OperationResult<List<AddressDto>>> GetAddresses(Guid uid)
    {
        var addresses = await _userRepository.GetAddressByUserId(uid);
        if (addresses == null)
            return OperationResult<List<AddressDto>>.NotFound();

        return OperationResult<List<AddressDto>>.Success(addresses.Select(UserMapper.MapTo).ToList());
    }

    public async Task<OperationResult<AddressDto>> AddAddress(Guid userId, AddAddressDto dto)
    {
        var user = await _userRepository.GetById(userId);
        if (user == null)
            return OperationResult<AddressDto>.NotFound();

        var address = UserMapper.MapTo(dto, userId);
        await _userRepository.AddAddress(address);
        await _userRepository.SaveChange();

        return OperationResult<AddressDto>.Success(UserMapper.MapTo(address));
    }

    public async Task<OperationResult> EditAddress(Guid userId, Guid aid, UpdateAddressDto dto)
    {
        var address = await _userRepository.GetAddressById(aid);
        if (address == null)
            return OperationResult.NotFound();

        if (address.UserId != userId)
            return OperationResult.Error();

        UserMapper.MapTo(address, dto);
        await _userRepository.UpdateAddress(address);
        await _userRepository.SaveChange();

        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAddress(Guid userId, Guid addressId)
    {
        var address = await _userRepository.GetAddressById(addressId);
        if (address == null)
            return OperationResult.NotFound();

        if (address.UserId != userId)
            return OperationResult.Error();

        await _userRepository.DeleteAddress(address);
        await _userRepository.SaveChange();

        return OperationResult.Success();
    }

    // Helper methods

    private string GenerateVerifyCode()
    {
        return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
    }

    private async Task<AuthResponseDto> GenerateAuthResponse(User user)
    {
        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshToken = _jwtService.GenerateRefreshToken();

        user.RefreshToken = refreshToken.HashRefreshToken();
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _userRepository.Update(user);
        await _userRepository.SaveChange();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            User = UserMapper.MapTo(user)
        };
    }

}
