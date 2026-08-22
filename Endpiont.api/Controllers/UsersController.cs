using Endpiont.api.Common;
using MatShop.Application.DTO.Users;
using MatShop.Application.Services.Users;
using MatShop.Application.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Endpiont.api.Controllers;

[Route("api")]
public class UsersController : BaseController
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }


    #region Admin
    [HttpGet("admin/users")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetUsers()
    {
        var result = await _userService.GetUsers();
        return ToActionResult(result);
    }


    [HttpGet("admin/users/{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        var result = await _userService.GetUserById(id);
        return ToActionResult(result);
    }

    #endregion

    #region User

    [HttpGet("profile")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = User.GetUserId();
        var result = await _userService.GetUserById(userId);
        return ToActionResult(result);
    }


    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await _userService.Register(dto);
        return ToActionResult(result);
    }


    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginByPasswordDto dto)
    {
        var result = await _userService.LoginByPassword(dto);
        return ToActionResult(result);
    }


    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto dto)
    {
        var result = await _userService.RefreshTokenAsync(dto.RefreshToken);
        return ToActionResult(result);
    }


    [HttpPost("revoke-token")]
    [Authorize]
    public async Task<IActionResult> RevokeToken()
    {
        var userId = User.GetUserId();
        var result = await _userService.RevokeTokenAsync(userId);
        return ToActionResult(result);
    }


    [HttpPost("forget-password")]
    public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto dto)
    {
        var result = await _userService.ForgetPassword(dto.PhoneNumber);
        return ToActionResult(result);
    }


    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        var userId = User.GetUserId();
        var result = await _userService.ResetPassword(userId, dto);
        return ToActionResult(result);
    }


    [HttpPost("send-phone-verify")]
    [Authorize]
    public async Task<IActionResult> SendPhoneVerifyCode()
    {
        var userId = User.GetUserId();
        var result = await _userService.SendPhoneVerifyCode(userId);
        return ToActionResult(result);
    }


    [HttpPost("verify-phone")]
    [Authorize]
    public async Task<IActionResult> VerifyPhoneNumber([FromBody] VerifyCodeDto dto)
    {
        var userId = User.GetUserId();
        var result = await _userService.VerifyPhoneNumber(userId, dto.Code);
        return ToActionResult(result);
    }

    #endregion

    #region Address


    [HttpGet("addresses")]
    [Authorize]
    public async Task<IActionResult> GetAddresses()
    {
        var userId = User.GetUserId();
        var result = await _userService.GetAddresses(userId);
        return ToActionResult(result);
    }


    [HttpGet("addresses/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> GetAddressById(Guid id)
    {
        var result = await _userService.GetAddressById(User.GetUserId(), id);
        return ToActionResult(result);
    }


    [HttpPost("addresses")]
    [Authorize]
    public async Task<IActionResult> AddAddress([FromBody] AddAddressDto dto)
    {
        var userId = User.GetUserId();
        var result = await _userService.AddAddress(userId, dto);
        return ToCreatedActionResult(result, nameof(GetAddressById), new{id = result.Data?.Id});
    }


    [HttpPut("addresses/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> EditAddress(Guid id, [FromBody] UpdateAddressDto dto)
    {
        var userId = User.GetUserId();
        var result = await _userService.EditAddress(userId, id, dto);
        return ToActionResult(result);
    }


    [HttpDelete("addresses/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteAddress(Guid id)
    {
        var userId = User.GetUserId();
        var result = await _userService.DeleteAddress(userId, id);
        return ToActionResult(result);
    }

    #endregion
}
