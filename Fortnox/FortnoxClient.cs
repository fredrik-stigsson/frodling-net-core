using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Caching.Distributed;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Fortnox;

// This class represent a fortnox client
public class FortnoxClient {

    #region Variables

    private readonly HttpClient? Client;
    private readonly ShopOptions? Options;
    private readonly JsonSerializerOptions JsonOptions;
    private readonly Random RandomGenerator;
    private readonly IDistributedCache DistributedCache;
    private readonly int BaseDelay = 1000;
    private readonly int MaxRetries = 6;

    #endregion

    #region Constructors

    // Create a new repository
    public FortnoxClient(HttpClient http_client, IOptionsSnapshot<ShopOptions> options, IDistributedCache distributedCache) {

        // Set values for instance variables
        this.Client = http_client;
        this.Options = options.Value;
        this.DistributedCache = distributedCache;
        this.JsonOptions = new() {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };
        this.RandomGenerator = new Random();

        // Set values for the client
        //this.Client.BaseAddress = new Uri("https://api.fortnox.se/3/");
        //this.Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //this.Client.DefaultRequestHeaders.Add("Client-Secret", this.Options.FortnoxOptions!.ClientSecret);
        //this.Client.DefaultRequestHeaders.Add("Access-Token", this.Options.FortnoxOptions!.AccessToken);
        
    } // End of the constructor

    #endregion

    #region Authorization methods

    //  Get tokens
    public async Task<FortnoxResponse<AuthorizationModel>> GetTokens() {

        // Create the response to return
        FortnoxResponse<AuthorizationModel>? fr = new FortnoxResponse<AuthorizationModel>();

        try {

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Create a request
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://fortnox.annytab.se/fortnox/tokens/Private")) {   

                    // Add headers
                    request.Headers.Add("Accept", "application/json");
                    request.Headers.Add("Authorization", "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("info@frodling.se:Fredde")));

                    // Get a response
                    HttpResponseMessage response = await this.Client!.SendAsync(request);

                    // Check the status code for the response
                    if (response.IsSuccessStatusCode == true) {

                        // Get string data
                        string data = await response.Content.ReadAsStringAsync();

                        // Deserialize the data into a response
                        fr = JsonSerializer.Deserialize<FortnoxResponse<AuthorizationModel>>(data.GetValueOrDefault(), this.JsonOptions);
                        
                        // Create cache options
                        DistributedCacheEntryOptions cacheEntryOptions = new DistributedCacheEntryOptions();
                        cacheEntryOptions.SetAbsoluteExpiration(TimeSpan.FromMinutes(60));

                        // Save data in cache
                        this.DistributedCache.SetString("FortnoxAccessToken", fr!.model!.AccessToken.GetValueOrDefault());

                    }
                    else if (response.StatusCode == HttpStatusCode.TooManyRequests) {
                                
                        // Wait before retrying
                        await Task.Delay(this.GetDelay(r));

                        // Retry
                        continue;
                    }
                    else {
                        
                        // Get string data
                        string data = await response.Content.ReadAsStringAsync();

                        // Add error data
                        fr.error = $"Get: https://fortnox.annytab.se/fortnox/tokens/Private. {Regex.Unescape(data)}";
                    }

                    // No problems (break out from the loop)
                    break;
                }

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop

        }
        catch (Exception ex) {

            // Add exception data
            fr!.error = $"Get: https://fortnox.annytab.se/fortnox/tokens/Private. {ex.ToString()}";
        }

        // Return the post
        return fr;

    } // End of the GetTokens method

    #endregion

    #region Add methods

    // Add a post
    public async Task<FortnoxResponse<R>> Add<R>(R root, string uri) {
        
        // Convert the post to json
        string json = JsonSerializer.Serialize<R>(root, this.JsonOptions);

        // Create the response to return
        FortnoxResponse<R> fr = new FortnoxResponse<R>();

        try {

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Create a request
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://api.fortnox.se/3/" + uri)) {   

                    // Add headers
                    request.Headers.Add("Accept", "application/json");
                    request.Headers.Add("Authorization", "Bearer " + this.GetAccessToken());

                    // Add body
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                    // Get the response
                    HttpResponseMessage response = await this.Client!.SendAsync(request);

                    // Check the status code for the response
                    if (response.IsSuccessStatusCode == true) {

                        // Get string data
                        string data = await response.Content.ReadAsStringAsync();

                        // Deserialize the data
                        fr.model = JsonSerializer.Deserialize<R>(data.GetValueOrDefault(), this.JsonOptions);

                    }
                    else if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden) {

                        // Refresh tokens and continue if successful
                        FortnoxResponse<AuthorizationModel> fram = await this.GetTokens();
                        if(fram.model != null) {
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
                        string data = await response.Content.ReadAsStringAsync();

                        // Add error data
                        fr.error = $"Add: {uri}. {Regex.Unescape(data)}";
                    }

                    // No problems (break out from the loop)
                    break;
                }

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop
            
        }
        catch (Exception ex) {

            // Add exception data
            fr.error = $"Add: {uri}. {ex.ToString()}";
        }

        // Return the response
        return fr;

    } // End of the Add method

    #endregion

    #region Update methods

    // Update a post
    public async Task<FortnoxResponse<R>> Update<R>(R root, string uri) {

        // Convert the post to json
        string json = JsonSerializer.Serialize<R>(root, this.JsonOptions);

        // Create the response to return
        FortnoxResponse<R> fr = new FortnoxResponse<R>();

        try {

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Create a request
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://api.fortnox.se/3/" + uri)) {   

                    // Add headers
                    request.Headers.Add("Accept", "application/json");
                    request.Headers.Add("Authorization", "Bearer " + this.GetAccessToken());

                    // Add body
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                    // Get the response
                    HttpResponseMessage response = await this.Client!.SendAsync(request);

                    // Check the status code for the response
                    if (response.IsSuccessStatusCode == true) {

                        // Get string data
                        string data = await response.Content.ReadAsStringAsync();

                        // Deserialize the data
                        fr.model = JsonSerializer.Deserialize<R>(data.GetValueOrDefault(), this.JsonOptions);
                    }
                    else if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden) {

                        // Refresh tokens and continue if successful
                        FortnoxResponse<AuthorizationModel> fram = await this.GetTokens();
                        if(fram.model != null) {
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
                        string data = await response.Content.ReadAsStringAsync();

                        // Add error data
                        fr.error = $"Update: {uri}. {Regex.Unescape(data)}";
                    }

                    // No problems (break out from the loop)
                    break;

                }

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop
        }
        catch (Exception ex) {

            // Add exception data
            fr.error = $"Update: {uri}. {ex.ToString()}";
        }

        // Return the response
        return fr;

    } // End of the Update method

    // Take an action
    public async Task<FortnoxResponse<R>> Action<R>(string uri) {

        // Create the response to return
        FortnoxResponse<R> fr = new FortnoxResponse<R>();

        try {

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Create a request
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "https://api.fortnox.se/3/" + uri)) {   

                    // Add headers
                    request.Headers.Add("Accept", "application/json");
                    request.Headers.Add("Authorization", "Bearer " + this.GetAccessToken());

                    // Get the response
                    HttpResponseMessage response = await this.Client!.SendAsync(request);

                    // Check the status code for the response
                    if (response.IsSuccessStatusCode == true) {

                        // Get string data
                        string data = await response.Content.ReadAsStringAsync();

                        // Deserialize the data
                        fr.model = JsonSerializer.Deserialize<R>(data.GetValueOrDefault(), this.JsonOptions);

                    }
                    else if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden) {

                        // Refresh tokens and continue if successful
                        FortnoxResponse<AuthorizationModel> fram = await this.GetTokens();
                        if(fram.model != null) {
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
                        string data = await response.Content.ReadAsStringAsync();

                        // Add error data
                        fr.error = $"Action: {uri}. {Regex.Unescape(data)}";
                    }

                    // No problems (break out from the loop)
                    break;
                }

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop 
            
        }
        catch (Exception ex) {

            // Add exception data
            fr.error = $"Action: {uri}. {ex.ToString()}";
        }

        // Return the response
        return fr;

    } // End of the Action method

    #endregion

    #region Get methods

    //  Get a list with posts or just a post
    public async Task<FortnoxResponse<R>> Get<R>(string uri) {

        // Create the response to return
        FortnoxResponse<R> fr = new FortnoxResponse<R>();

        try {

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Create a request
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://api.fortnox.se/3/" + uri)) {   

                    // Add headers
                    request.Headers.Add("Accept", "application/json");
                    request.Headers.Add("Authorization", "Bearer " + this.GetAccessToken());

                    // Get the response
                    HttpResponseMessage response = await this.Client!.SendAsync(request);

                    // Check the status code for the response
                    if (response.IsSuccessStatusCode == true) {

                        // Get string data
                        string data = await response.Content.ReadAsStringAsync();

                        // Deserialize the data
                        fr.model = JsonSerializer.Deserialize<R>(data.GetValueOrDefault(), this.JsonOptions);
                    }
                    else if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden) {

                        // Refresh tokens and continue if successful
                        FortnoxResponse<AuthorizationModel> fram = await this.GetTokens();
                        if(fram.model != null) {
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
                        string data = await response.Content.ReadAsStringAsync();

                        // Add error data
                        fr.error = $"Get: {uri}. {Regex.Unescape(data)}";
                    }

                    // No problems (break out from the loop)
                    break;

                }

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop

        }
        catch (Exception ex) {

            // Add exception data
            fr.error = $"Get: {uri}. {ex.ToString()}";
        }

        // Return the post
        return fr;

    } // End of the Get method

    #endregion

    #region Delete methods

    // Delete a post
    public async Task<FortnoxResponse<bool>> Delete(string uri) {

        // Create the response to return
        FortnoxResponse<bool> fr = new FortnoxResponse<bool>();

        // Indicate success
        fr.model = true;

        try {

            // Implement a retry pattern
            for (int r = 0; r < this.MaxRetries; r++) {

                // Create a request
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, "https://api.fortnox.se/3/" + uri)) {   

                    // Add headers
                    request.Headers.Add("Accept", "application/json");
                    request.Headers.Add("Authorization", "Bearer " + this.GetAccessToken());

                    // Get the response
                    HttpResponseMessage response = await this.Client!.SendAsync(request);

                    // Check the status code for the response
                    if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden) {

                        // Refresh tokens and continue if successful
                        FortnoxResponse<AuthorizationModel> fram = await this.GetTokens();
                        if(fram.model != null) {
                            continue;
                        }
                    }
                    else if (response.StatusCode == HttpStatusCode.TooManyRequests || response.StatusCode == HttpStatusCode.ServiceUnavailable) {
                        
                        // Wait before retrying
                        await Task.Delay(this.GetDelay(r));

                        // Retry
                        continue;
                    }
                    else if (response.IsSuccessStatusCode == false) {

                        // Get string data
                        string data = await response.Content.ReadAsStringAsync();

                        // Add error data
                        fr.model = false;
                        fr.error = $"Delete: {uri}. {Regex.Unescape(data)}";
                    }

                    // No problems (break out from the loop)
                    break;
                }

            } // End of the for (int r = 0; r < this.MaxRetries; r++) loop

        }
        catch (Exception ex) {

            // Add exception data
            fr.model = false;
            fr.error = $"Delete: {uri}. {ex.ToString()}";
        }

        // Return the response
        return fr;

    } // End of the Delete method

    #endregion

    #region Helper methods

    // Get an access token
    private string GetAccessToken() {

        // Get the cached settings
        string? data = this.DistributedCache.GetString("FortnoxAccessToken");
        
        // Return access token
        return data.GetValueOrDefault();

    } // End of the GetAccessToken method
    
    // Get a delay in milliseconds
    private int GetDelay(int r) {

        return (this.BaseDelay * (int)Math.Pow(2d, (double)r)) + (this.RandomGenerator.Next(0, this.BaseDelay));

    } // End of the GetDelay method
    
    #endregion

} // End of the class