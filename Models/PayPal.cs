using System.Text.Json.Serialization;

namespace PayPal;

#region Authorization

// This class represents authorization
public class AuthorizationModel
{
    [JsonPropertyName("scope")]
    public string? Scope { get; set; }

    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; }

    [JsonPropertyName("token_type")]
    public string? TokenType { get; set; }

    [JsonPropertyName("app_id")]
    public string? AppId { get; set; }

    [JsonPropertyName("expires_in")]
    public int? ExpiresIn { get; set; }

    [JsonPropertyName("nonce")]
    public string? Nonce { get; set; }

} // End of the class

#endregion

#region Order

public class CreateOrderRequest
{
    [JsonPropertyName("intent")]
    public string? Intent { get; set; }

    [JsonPropertyName("purchase_units")]
    public List<PurchaseUnit>? PurchaseUnits { get; set; }
}

public class Amount
{
    [JsonPropertyName("currency_code")]
    public string? CurrencyCode { get; set; }

    [JsonPropertyName("value")]
    public string? Value { get; set; }

    [JsonPropertyName("breakdown")]
    public Breakdown? Breakdown { get; set; }
}

public class Breakdown
{
    [JsonPropertyName("item_total")]
    public Total? ItemTotal { get; set; }

    [JsonPropertyName("shipping")]
    public Total? Shipping { get; set; }

    [JsonPropertyName("tax_total")]
    public Total? TaxTotal { get; set; }
}

public class Item
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("unit_amount")]
    public Total? UnitAmount { get; set; }

    [JsonPropertyName("quantity")]
    public string? Quantity { get; set; }

    [JsonPropertyName("category")]
    public string? Category { get; set; }

    [JsonPropertyName("sku")]
    public string? Sku { get; set; }

    [JsonPropertyName("image_url")]
    public string? ImageUrl { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }
}

public class Total {

    [JsonPropertyName("currency_code")]
    public string? CurrencyCode { get; set; }

    [JsonPropertyName("value")]
    public string? Value { get; set; }
}

public class PurchaseUnit
{
    [JsonPropertyName("invoice_id")]
    public string? InvoiceId { get; set; }

    [JsonPropertyName("amount")]
    public Amount? Amount { get; set; }

    [JsonPropertyName("items")]
    public List<Item>? Items { get; set; }
}

#endregion