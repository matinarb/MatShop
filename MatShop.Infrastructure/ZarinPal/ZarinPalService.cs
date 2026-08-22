using System.Net.Http.Json;
using MatShop.Contract;
using Microsoft.Extensions.Configuration;

namespace MatShop.Infrastructure.ZarinPal;

public class ZarinPalService : IZarinPalService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    private const string RequestUrl = "request.json";
    private const string VerifyUrl = "verify.json";

    public ZarinPalService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _httpClient.BaseAddress = new Uri("https://api.zarinpal.com/pg/v4/payment/");
    }

    private string MerchantId =>
        _configuration["ZarinPal:MerchantId"]
        ?? throw new Exception("ZarinPal MerchantId is not configured.");

    public async Task<string> RequestPaymentAsync(long amount, string description, string callbackUrl, object? metadata = null)
    {
        var dto = new ZarinPalRequestDto
        {
            merchant_id = MerchantId,
            amount = amount,
            description = description,
            callback_url = callbackUrl,
            metadata = metadata
        };

        var response = await _httpClient.PostAsJsonAsync(RequestUrl, dto);

        if (!response.IsSuccessStatusCode)
            throw new Exception("ارتباط با زرین‌پال برقرار نشد.");

        var result = await response.Content.ReadFromJsonAsync<ZarinPalRequestResponse>();

        if (result?.data?.code == 100 && !string.IsNullOrWhiteSpace(result.data.authority))
            return result.data.authority;

        var message = result?.errors?.message ?? result?.data?.message ?? "خطای نامشخص از زرین‌پال";
        throw new Exception(message);
    }

    public async Task<(bool IsSuccess, string? RefId, string? Message)> VerifyPaymentAsync(string authority, long amount)
    {
        var dto = new ZarinPalVerifyDto
        {
            merchant_id = MerchantId,
            amount = amount,
            authority = authority
        };

        var response = await _httpClient.PostAsJsonAsync(VerifyUrl, dto);

        if (!response.IsSuccessStatusCode)
            return (false, null, "ارتباط با زرین‌پال برقرار نشد.");

        var result = await response.Content.ReadFromJsonAsync<ZarinPalVerifyResponse>();

        if (result?.data == null)
            return (false, null, "پاسخ نامعتبر از زرین‌پال.");

        if (result.data.code == 100 || result.data.code == 101)
            return (true, result.data.ref_id, result.data.message ?? "پرداخت موفق بود.");

        return (false, null, result.data.message ?? "پرداخت تأیید نشد.");
    }
}
