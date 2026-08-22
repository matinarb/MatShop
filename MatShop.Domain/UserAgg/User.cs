using System;
using System.Diagnostics.Contracts;
using MatShop.Domain.OrderAgg;
using MatShop.Domain.Shared;
using MatShop.Domain.Shared.Exceptions;
using MatShop.Domain.Shared.Services;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Domain.UserAgg;

public class User : BaseEntity
{
    public required PhoneNumber PhoneNumber { get; set; }
    public required string Name { get; set; }
    public required string PasswordHash { get; set; }
    public UserRole Role { get; set; }
    public bool IsVerified { get; set; }
    public string? VerifyCode { get; set; }
    public DateTime? VerifyCodeExpiresAt { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }

    #region Relations
    public ICollection<Order>? Orders { get; set; }

    #endregion
}

public enum UserRole
{
    Admin,
    Client
}