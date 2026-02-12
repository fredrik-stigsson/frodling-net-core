namespace Annytab.Frodling.Options;

// This class represents app options
public class ShopOptions {

    #region Variables

    public GeneralOptions? GeneralOptions { get; set; } = null;
    public EmailOptions? EmailOptions { get; set; } = null;
    public PayPalOptions? PayPalOptions { get; set; } = null;
    public FortnoxOptions? FortnoxOptions { get; set; } = null;
    public string? RedisConnectionString { get; set; } = "";
    public double? CacheExpirationInMinutes { get; set; } = 240;

    #endregion

} // End of the class

// This class represent email settings
public class GeneralOptions {

    #region Variables

    public string? Name { get; set; } = null;
    public string? BaseUrl { get; set; } = null;
    public string? FrontendCulture { get; set; } = null;
    public string? BackendCulture { get; set; } = null;
    public DateTime? ClosedForVacation { get; set; } = null;

    #endregion

} // End of the class

// This class represent email settings
public class EmailOptions {

    #region Variables

    public string? Host { get; set; } = null;
    public int? Port { get; set; } = null;
    public string? Address { get; set; } = null;
    public string? Password { get; set; } = null;
    public bool? UseSsl { get; set; } = null;

    #endregion

} // End of the class

// This class represent paypal settings
public class PayPalOptions {

    #region Variables

    public string? BaseUri { get; set; } = null;
    public string? ClientId { get; set; } = null;
    public string? ClientSecret { get; set; } = null;

    #endregion

} // End of the class

// This class represent fortnox settings
public class FortnoxOptions {

    #region Variables

    public string? ClientSecret { get; set; } = null;
    public string? Email { get; set; } = null;
    public string? Password { get; set; } = null;
    public string? BaseCurrency { get; set; } = null;
    public string? PriceList { get; set; } = null;
    public decimal? PenaltyInterest { get; set; } = 0.10M;
    public string? SalesVatTypeSE { get; set; } = "SEVAT";
    public int? SalesAccountSE25 { get; set; } = 3001;
    public int? SalesAccountSE12 { get; set; } = 3002;
    public int? SalesAccountSE6 { get; set; } = 3003;
    public int? SalesAccountSE0 { get; set; } = 3004;
    public int? SalesAccountSEREVERSEDVAT { get; set; } = 3231;
    public int? SalesAccountEUVAT { get; set; } = 3106;
    public int? SalesAccountEUREVERSEDVAT { get; set; } = 3108;
    public int? SalesAccountEXPORT { get; set; } = 3105;
    public int? PurchaseAccount { get; set; } = 4000;
    public int? StockAccount { get; set; } = 1460;
    public int? StockChangeAccount { get; set; } = 4990;

    #endregion

} // End of the class