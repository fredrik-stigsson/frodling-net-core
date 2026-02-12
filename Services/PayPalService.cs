using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Caching.Distributed;
using Annytab.Frodling.Options;
using Annytab.Frodling.Models;

namespace Annytab.Frodling.Services;

// This class handles paypal
public class PayPalService {

    #region Variables

    private readonly ILogger<PayPalService> Logger;
    private readonly IHttpClientFactory HttpClientFactory;
    private readonly ShopOptions ShopOptions;
    private readonly IDistributedCache DistributedCache;
    private readonly JsonSerializerOptions JsonOptions;
    private readonly Random RandomGenerator;
    private readonly int BaseDelay = 1000;
    private readonly int MaxRetries = 4;

    #endregion

    #region Constructors

    // Creates a new instance
    public PayPalService(ILogger<PayPalService> logger, IHttpClientFactory httpClientFactory, IOptionsSnapshot<ShopOptions> shopOptions, IDistributedCache distributedCache) {

        // Set values for instance variables
        this.Logger = logger;
        this.HttpClientFactory = httpClientFactory;
        this.ShopOptions = shopOptions.Value;
        this.DistributedCache = distributedCache;
        this.JsonOptions = new() {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };
        this.RandomGenerator = new Random();

    } // End of the constructor

    #endregion

    #region Authorization methods

    //  Get tokens
    public async Task<PayPal.AuthorizationModel?> GetTokens() {

        // Create the response to return
        PayPal.AuthorizationModel? authorization = new PayPal.AuthorizationModel();

        try {

            HttpClient client = this.HttpClientFactory.CreateClient("default");

            // Create a request
            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, this.ShopOptions!.PayPalOptions!.BaseUri + "/v1/oauth2/token")) {   

                // Add headers
                request.Headers.Add("Accept", "application/json");
                request.Headers.Add("Authorization", "Basic " + 
                    Convert.ToBase64String(Encoding.UTF8.GetBytes(this.ShopOptions!.PayPalOptions!.ClientId + ":" + this.ShopOptions!.PayPalOptions!.ClientSecret)));

                // Add body
                List<KeyValuePair<string, string>> nvc = new List<KeyValuePair<string, string>>();
                nvc.Add(new KeyValuePair<string, string>("grant_type", "client_credentials"));
                request.Content = new FormUrlEncodedContent(nvc);

                // Get a response
                HttpResponseMessage response = await client!.SendAsync(request);

                // Check the status code for the response
                if (response.IsSuccessStatusCode == true) {

                    // Get string data
                    string data = await response.Content.ReadAsStringAsync();

                    // Deserialize the data into a response
                    authorization = JsonSerializer.Deserialize<PayPal.AuthorizationModel>(data.GetValueOrDefault(), this.JsonOptions);
                    
                    // Create cache options
                    DistributedCacheEntryOptions cacheEntryOptions = new DistributedCacheEntryOptions();
                    cacheEntryOptions.SetAbsoluteExpiration(TimeSpan.FromSeconds(Convert.ToDouble(authorization!.ExpiresIn.GetValueOrDefault() - 60)));

                    // Save data in cache
                    this.DistributedCache.SetString("PayPalAccessToken", authorization.AccessToken.GetValueOrDefault());

                }
                else {
                    
                    // Get string data
                    string data = await response.Content.ReadAsStringAsync();

                    // Log error data
                    this.Logger.LogError("PayPal (POST), /oauth2/token: " + data);
                }
            }
        }
        catch (Exception ex) {

            // Log exception
            this.Logger.LogError("PayPal (POST), /oauth2/token: " + ex.ToString());
        }

        // Return the post
        return authorization;

    } // End of the GetTokens method

    #endregion

    #region Order methods

    // Create an order
    public async Task<string> CreateOrder(OrderModel order) {

        // Create the response data model to return
        string result = "{}";
        
        // Create a order request model
        PayPal.CreateOrderRequest requestModel = new PayPal.CreateOrderRequest();
        requestModel.Intent = "CAPTURE";
        requestModel.PurchaseUnits = new List<PayPal.PurchaseUnit> {
            new PayPal.PurchaseUnit {
                InvoiceId = "FR-" + order.Id.GetValueOrDefault(),
                Amount = new PayPal.Amount{
                    CurrencyCode = "SEK",
                    Value = order.Total.GetValueOrDefault().ToString("##.##", CultureInfo.InvariantCulture),
                    Breakdown = new PayPal.Breakdown {
                        ItemTotal = new PayPal.Total {
                            CurrencyCode = "SEK",
                            Value = order.SubTotal.GetValueOrDefault(0M).ToString("##.##", CultureInfo.InvariantCulture)
                        },
                        Shipping = new PayPal.Total {
                            CurrencyCode = "SEK",
                            Value = order.FreightTotal.GetValueOrDefault(0M).ToString("##.##", CultureInfo.InvariantCulture)
                        },
                        TaxTotal = new PayPal.Total {
                            CurrencyCode = "SEK",
                            Value = order.VatTotal.GetValueOrDefault(0M).ToString("##.##", CultureInfo.InvariantCulture)
                        }
                    }
                },
                Items = new List<PayPal.Item>(10)
            }
        };

        // Loop order items
        foreach(OrderItemModel item in order!.OrderItems!) {

            requestModel.PurchaseUnits[0]!.Items!.Add(
                new PayPal.Item {
                    Name = item.ProductName,
                    Sku = item.ProductCode,
                    Quantity = item.Quantity.GetValueOrDefault(0M).ToString("##.##", CultureInfo.InvariantCulture),
                    UnitAmount = new PayPal.Total {
                        CurrencyCode = "SEK",
                        Value = Math.Round(item.UnitPrice.GetValueOrDefault(0M), 2, MidpointRounding.AwayFromZero).ToString("##.##", CultureInfo.InvariantCulture)
                    }
                }
            );
        }

        // Serialize the model to json
        string json = JsonSerializer.Serialize<PayPal.CreateOrderRequest>(requestModel!, this.JsonOptions);

        try {

            HttpClient client = this.HttpClientFactory.CreateClient("default");

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Create a request
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, this.ShopOptions!.PayPalOptions!.BaseUri + "/v2/checkout/orders")) {   

                    // Add headers
                    request.Headers.Add("Accept", "application/json");
                    //request.Headers.Add("PayPal-Request-Id", Guid.NewGuid().ToString());
                    request.Headers.Add("Authorization", "Bearer " + this.GetAccessToken());

                    // Add body
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                    // Get the response
                    HttpResponseMessage response = await client!.SendAsync(request);

                    // Check the status code for the response
                    if (response.IsSuccessStatusCode == true) {

                        // Get string data
                        result = await response.Content.ReadAsStringAsync();
                    }
                    else if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden) {

                        // Refresh tokens and continue if successful
                        PayPal.AuthorizationModel? authorization = await this.GetTokens();
                        if(authorization != null) {
                            continue;
                        }
                    }
                    else if (response.StatusCode == HttpStatusCode.TooManyRequests || response.StatusCode == HttpStatusCode.ServiceUnavailable) {
                        
                        // Wait before retrying
                        await Task.Delay(this.GetDelay(r));

                        // Retry
                        continue;
                    }
                    else {
                        
                        // Get string data
                        result = await response.Content.ReadAsStringAsync();
                    }

                    // No problems (break out from the loop)
                    break;
                }

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop
            
        }
        catch (Exception ex) {

            // Add exception data
            result = "{ \"Exception\": " + ex.ToString() +  "}";
        }

        // Return result
        return result;

    } // End of the CreateCheckout method

    // Capture an order
    public async Task<string> CaptureOrder(string id ="") {

        // Create the model to return
        string result = "{}";

        try {

            HttpClient client = this.HttpClientFactory.CreateClient("default");

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Create a request
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, this.ShopOptions!.PayPalOptions!.BaseUri + $"/v2/checkout/orders/{id}/capture")) {   

                    // Add headers
                    request.Headers.Add("Accept", "application/json");
                    //request.Headers.Add("PayPal-Request-Id", Guid.NewGuid().ToString());
                    request.Headers.Add("Authorization", "Bearer " + this.GetAccessToken());

                    // Add body
                    request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

                    // Get the response
                    HttpResponseMessage response = await client!.SendAsync(request);

                    // Check the status code for the response
                    if (response.IsSuccessStatusCode == true) {

                        // Get string data
                        result = await response.Content.ReadAsStringAsync();
                    }
                    else if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden) {

                        // Refresh tokens and continue if successful
                        PayPal.AuthorizationModel? authorization = await this.GetTokens();
                        if(authorization != null) {
                            continue;
                        }
                    }
                    else if (response.StatusCode == HttpStatusCode.TooManyRequests || response.StatusCode == HttpStatusCode.ServiceUnavailable) {
                        
                        // Wait before retrying
                        await Task.Delay(this.GetDelay(r));

                        // Retry
                        continue;
                    }
                    else {
                        
                        // Get string data
                        result = await response.Content.ReadAsStringAsync();
                    }

                    // No problems (break out from the loop)
                    break;
                }

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop
            
        }
        catch (Exception ex) {

            // Add exception data
            result = "{ \"Exception\": " + ex.ToString() +  "}";
        }
        
        // Return result
        return result;

    } // End of the GetCheckout method

    #endregion

    #region Helper methods

    // Get an access token
    private string GetAccessToken() {

        // Get the cached settings
        string? data = this.DistributedCache.GetString("PayPalAccessToken");
        
        // Return access token
        return data.GetValueOrDefault();

    } // End of the GetAccessToken method
    
    // Get a delay in milliseconds
    private int GetDelay(int r) {

        return (this.BaseDelay * (int)Math.Pow(2d, (double)r)) + (this.RandomGenerator.Next(0, this.BaseDelay));

    } // End of the GetDelay method
    
    #endregion

} // End of the class