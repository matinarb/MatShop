namespace MatShop.Application.DTO.Users;

public class UpdateAddressDto
{
    public required string PostalCode { get; set; }
    public required string HouseNumber { get; set; }
    public required string Province { get; set; }
    public required string City { get; set; }
    public required string HomeAddress { get; set; }
}