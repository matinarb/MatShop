namespace MatShop.Infrastructure.ZarinPal;

public class ZarinPalRequestDto
{
    public string merchant_id { get; set; } = default!;
    public long amount { get; set; }
    public string callback_url { get; set; } = default!;
    public string description { get; set; } = default!;
    public object? metadata { get; set; }
}

public class ZarinPalRequestResponse
{
    public ZarinPalRequestData? data { get; set; }
    public ZarinPalErrorResponse? errors { get; set; }
}

public class ZarinPalRequestData
{
    public int code { get; set; }
    public string? message { get; set; }
    public string? authority { get; set; }
    public string? fee_type { get; set; }
    public int fee { get; set; }
}

public class ZarinPalVerifyDto
{
    public string merchant_id { get; set; } = default!;
    public long amount { get; set; }
    public string authority { get; set; } = default!;
}

public class ZarinPalVerifyResponse
{
    public ZarinPalVerifyData? data { get; set; }
    public ZarinPalErrorResponse? errors { get; set; }
}

public class ZarinPalVerifyData
{
    public int code { get; set; }
    public string? message { get; set; }
    public string? card_hash { get; set; }
    public string? card_pan { get; set; }
    public string? ref_id { get; set; }
    public string? fee_type { get; set; }
    public int fee { get; set; }
}

public class ZarinPalErrorResponse
{
    public string? code { get; set; }
    public string? message { get; set; }
}
