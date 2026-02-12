using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Controllers;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Services;

// This class handles common methods
public class CommonService {

    #region Variables

    private readonly ILogger<CommonService> Logger;
    private readonly IHttpClientFactory HttpClientFactory;
    private readonly ShopOptions ShopOptions;

    #endregion

    #region Constructors

    // Creates a new instance
    public CommonService(ILogger<CommonService> logger, IHttpClientFactory httpClientFactory, IOptionsSnapshot<ShopOptions> shopOptions) {

        // Set values for instance variables
        this.Logger = logger;
        this.HttpClientFactory = httpClientFactory;
        this.ShopOptions = shopOptions.Value;

    } // End of the constructor

    #endregion

    #region Calculation methods

    // Get order totals from a shopping cart with items
    public OrderTotalModel GetOrderTotals(IList<OrderItemModel> items) {

        // Create the model to return
        OrderTotalModel cartTotals = new OrderTotalModel();

        // Freight type
        int freightType = -1;

        // Loop items
        foreach(OrderItemModel item in items) {

            // Calculate values
            decimal weight_in_gram = Math.Round(item.Quantity.GetValueOrDefault(0M) * item.WeightInGram.GetValueOrDefault(0M), 2, MidpointRounding.AwayFromZero);
            decimal sub_total = Math.Round(item.Quantity.GetValueOrDefault(0M) * item.UnitPrice.GetValueOrDefault(0M), 2, MidpointRounding.AwayFromZero);
            //decimal vat_total =  Math.Round(sub_total * item.VatRate.GetValueOrDefault(0M), 2, MidpointRounding.AwayFromZero);
            decimal vat_total =  Math.Round(item.Quantity.GetValueOrDefault(0M) * item.UnitPrice.GetValueOrDefault(0M) * item.VatRate.GetValueOrDefault(0M), 2, MidpointRounding.AwayFromZero);

            // Update freight type
            if(item.FreightType.GetValueOrDefault(0) > freightType) {
                freightType = item.FreightType.GetValueOrDefault(0);
            }

            // Add to totals
            cartTotals.TotalWeightGram += weight_in_gram;
            cartTotals.SubTotal += sub_total;
            cartTotals.VatTotal += vat_total;

            // Add to Vat specification
            if(cartTotals.VatSpecification!.ContainsKey(item.VatRate.GetValueOrDefault(0M))) {
                cartTotals.VatSpecification[item.VatRate.GetValueOrDefault(0M)].TaxableAmount += sub_total;
                cartTotals.VatSpecification[item.VatRate.GetValueOrDefault(0M)].TaxAmount += vat_total;
            }
            else {
                cartTotals.VatSpecification.Add(item.VatRate.GetValueOrDefault(0M), new VatSpecificationModel {
                    TaxableAmount = sub_total,
                    TaxAmount = vat_total
                });
            }

            // Loop subrows
            if(item.SubRows != null) {
                foreach(OrderItemModel sub_item in item.SubRows) {
                    
                    // Add to weight
                    cartTotals.TotalWeightGram += Math.Round((item.Quantity.GetValueOrDefault(0M) * sub_item.Quantity.GetValueOrDefault(0M) * sub_item.WeightInGram.GetValueOrDefault(0M)), 2, MidpointRounding.AwayFromZero);
                }
            }
        }

        // Calculate freight and add freight specification
        decimal freight = this.GetFreight(freightType, cartTotals.TotalWeightGram.GetValueOrDefault(0M), 1M);
        foreach(KeyValuePair<decimal, VatSpecificationModel> entry in cartTotals.VatSpecification!) {
            
            // Calculate totals
            decimal sub_total = 0;
            decimal vat_total = 0;
            if(cartTotals.SubTotal.GetValueOrDefault(0M) > 0) {
                sub_total = freight * (entry.Value.TaxableAmount.GetValueOrDefault(0M) / cartTotals.SubTotal.GetValueOrDefault(0M));
                vat_total = Math.Round(entry.Key * sub_total, 2, MidpointRounding.AwayFromZero);
                sub_total = Math.Round(sub_total, 2, MidpointRounding.AwayFromZero);
            }
            

            // Add to vat specification
            cartTotals.VatSpecification[entry.Key].TaxableAmount += sub_total;
            cartTotals.VatSpecification[entry.Key].TaxAmount += vat_total;

            // Add to Freight
            cartTotals.FreightSpecification!.Add(entry.Key, sub_total);

            // Add to totals
            cartTotals.FreightTotal += sub_total;
            cartTotals.VatTotal += vat_total;
        }

        // Calculate totals
        decimal total = cartTotals.SubTotal.GetValueOrDefault(0M) + cartTotals.FreightTotal.GetValueOrDefault(0M) + cartTotals.VatTotal.GetValueOrDefault(0M);
        // cartTotals.Total = Math.Round(total, 0, MidpointRounding.AwayFromZero);
        // cartTotals.Rounding = cartTotals.Total - total;
        cartTotals.Total = Math.Round(total, 2, MidpointRounding.AwayFromZero);
        cartTotals.Rounding = 0M;

        // Return totals
        return cartTotals;

    } // End of GetOrderTotals model

    // Calculate a price based on discount and vat
    public decimal GetPrice(decimal? unitPrice, decimal vatFactor = 1M, decimal discountFactor = 1M) {

        return Math.Round(unitPrice.GetValueOrDefault() * vatFactor * discountFactor, 2, MidpointRounding.AwayFromZero);

    } // End of the GetPrice method

    // Calculate freight based on weight
    public decimal GetFreight(Int32 freightType, decimal weightInGram = 0M, decimal vatFactor = 1M) { 

        // Calculate freight
        //decimal freight = 13M + Math.Round(Math.Clamp(weightInGram - 50M, 0, decimal.MaxValue) * 0.25M, 2, MidpointRounding.AwayFromZero);
        decimal freight = 5M;

        // Calculate Freight
        if(freightType == 0) {

            // Letter
            // 50	15,00	1
            // 100	30,00	2
            // 250	45,00	3
            // 500	60,00	4
            // 1 000	90,00	6
            // 2 000	120,00	8
            if (weightInGram == 0M) {
                freight = 0M;
            }
            else if (weightInGram < 50M) {
                freight += 15M;
            }
            else if (weightInGram < 100M) {
                freight += 30M;
            }
            else if (weightInGram < 250M) {
                freight += 45M;
            }
            else if (weightInGram < 500M) {
                freight += 60M;
            }
            else if (weightInGram < 1000M) {
                freight += 90M;
            }
            else if (weightInGram < 2000M) {
                freight += 120M;
            }
            else {
                freight += 400M;
            }
        }
        else {

            // Parcel
            // 1000	74,00
            // 2000	109,00
            // 3000	122,00
            // 5000	149,00
            // 10000	199,00
            // 15000	240,00
            // 20000	285,00
            if (weightInGram == 0M) {
                freight = 0M;
            }
            else if (weightInGram < 1000M) {
                freight += 74M;
            }
            else if (weightInGram < 2000M) {
                freight += 109M;
            }
            else if (weightInGram < 3000M) {
                freight += 122M;
            }
            else if (weightInGram < 5000M) {
                freight += 149M;
            }
            else if (weightInGram < 10000M) {
                freight += 199M;
            }
            else if (weightInGram < 15000M) {
                freight += 240M;
            }
            else if (weightInGram < 20000M) {
                freight += 285M;
            }
            else if (weightInGram < 30000M) {
                freight += 400M;
            }
            else if (weightInGram < 40000M) {
                freight += 600M;
            }
            else {
                freight += 900M;
            }

        }

        // Return freight
        return Math.Round(freight * vatFactor, 2, MidpointRounding.AwayFromZero);

    } // End of the GetFreight method
 
    #endregion

    #region Generators

    // Generate a random string
    public string GenerateRandomString(Random rnd, Int32 length) {
        
        // Create the string to return
        string text = "";

        // Create an array with possible chars
        Char[] possible = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789#!+-%&=".ToCharArray();

        // Create the password
        for (int i = 0; i < length; i++)
        {
            Int32 randomNumber = rnd.Next(possible.Length);
            text += possible[randomNumber];
        }

        // Return string
        return text;

    } // End of the GenerateRandomString method

    #endregion

    #region Parsing

    // Parse a string to a valid decimal
    public decimal ParseValidDecimal(string number, decimal min = decimal.MinValue, decimal max = decimal.MaxValue) {

        // Create the decimal to return
        decimal result = 0M;

        // Try to parse to decimal
        decimal.TryParse(number.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out result);

        // Make sure the result is within boundaries
        if(result < min) {
            result = min;
        }
        if(result > max) {
            result = max;
        }

        // Return a valid decimal
        return result;

    } // End of the ParseValidDecimal method

    // Parse a string to a valid integer
    public Int32 ParseValidInteger(string number, Int32 min = Int32.MinValue, Int32 max = Int32.MaxValue) {

        // Create the decimal to return
        Int32 result = 0;

        // Try to parse to integer
        Int32.TryParse(number, NumberStyles.Any, CultureInfo.InvariantCulture, out result);

        // Make sure the result is within boundaries
        if(result < min) {
            result = min;
        }
        if(result > max) {
            result = max;
        }

        // Return a valid integer
        return result;

    } // End of the ParseValidInteger method

    // Parse a string to a valid long value
    public decimal ParseValidLong(string number, Int64 min = Int64.MinValue, Int64 max = Int64.MaxValue) {

        // Create the decimal to return
        Int64 result = 0;

        // Try to parse to integer
        Int64.TryParse(number, NumberStyles.Any, CultureInfo.InvariantCulture, out result);

        // Make sure the result is within boundaries
        if(result < min) {
            result = min;
        }
        if(result > max) {
            result = max;
        }

        // Return a valid long value
        return result;

    } // End of the ParseValidLong method

    // Parse a string to a valid date time value
    public DateTime ParseValidDateTime(string date) {

        // Create the variable to return
        DateTime result = DateTime.MinValue;

        // Try to parse the date
        DateTime.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result);

        // Return the result
        return result;

    } // End of the ParseValidDateTime method

    #endregion

    #region Validation

    // Validate a page name
    public bool ValidatePageName(string page_name) {

        // Create char arrays
        char[] characters = page_name.ToCharArray();
        char[] control_characters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_-".ToCharArray();
        for (int i = 0; i < characters.Length; i++) {

            bool correct = false;
            for (int j = 0; j < control_characters.Length; j++) {

                if (characters[i] == control_characters[j]) {
                    correct = true;
                    break;
                }
            }

            if (correct == false) {
                return false;
            }
        }

        // Return success
        return true;

    } // End of the ValidatePageName method

    // Verify google recaptcha, returns a score from 0 to 1
    public async Task<decimal> VerifyGoogleRecaptcha(string token, string userIpAddress) {

        // Variables
        GoogleRecaptchaResponse? Result = null;

        // Create a client
        HttpClient client = this.HttpClientFactory.CreateClient("default");

        try {

            // Get a response
            HttpResponseMessage response = await client.PostAsync($"https://www.google.com/recaptcha/api/siteverify", 
                new FormUrlEncodedContent(
                    new List<KeyValuePair<string, string>> {
                        new KeyValuePair<string, string>("secret", "6LcmlHcmAAAAAH_tzwEZzHpxJfQMqnLBZJVlboIi"),
                        new KeyValuePair<string, string>("response", token),
                        new KeyValuePair<string, string>("remoteip", userIpAddress)
                    }
                )
            );

            // Check the status code for the response
            if (response.IsSuccessStatusCode == true) {

                // Get string data
                string data = await response.Content.ReadAsStringAsync();

                // Deserialize the data
                Result = JsonSerializer.Deserialize<GoogleRecaptchaResponse>(data);
            }
            else {

                // Get string data
                string data = await response.Content.ReadAsStringAsync();

                // Log the error
                this.Logger.LogError($"VerifyGoogleRecaptcha (Error): {data}");

            }
        }
        catch (Exception ex) {

            // Log the exception
            this.Logger.LogError($"VerifyGoogleRecaptcha (Exception): {ex.ToString()}");
        }

        // Return success
        return Result != null ? Result.score.GetValueOrDefault(0M) : 0M;

    } // End of the VerifyGoogleRecaptcha method
    
    #endregion

    #region Message service

    // Send an email
    public async Task SendEmail(BaseController controller, string from, string to, string subject, string message, IList<Stream>? streams = null, IList<string>? fileNames = null) {
        
        // Add view data
        ViewDataDictionary viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
        viewData.Add("Subject", subject);
        viewData.Add("Message", message);
        
        // Get the email body
        string body = await controller.RenderViewToString("/Views/Shared/_Email.cshtml", viewData);

        // Create an smtp client
        SmtpClient smtp = new SmtpClient(this.ShopOptions.EmailOptions!.Host.GetValueOrDefault(), this.ShopOptions.EmailOptions!.Port.GetValueOrDefault(0));
        smtp.Credentials = new NetworkCredential(this.ShopOptions.EmailOptions!.Address.GetValueOrDefault(), this.ShopOptions.EmailOptions!.Password.GetValueOrDefault());

        // Check if SSL should be used
        if (this.ShopOptions.EmailOptions!.UseSsl.GetValueOrDefault(false) == false) {
            
            smtp.EnableSsl = true;
        }

        // Try to send the email message
        try {

            // Create the mail message instance
            MailMessage mailMessage = new MailMessage(this.ShopOptions.EmailOptions!.Address.GetValueOrDefault(), to);

            // Add reply to addresses
            mailMessage.ReplyToList.Add(from);

            // Create the mail message
            mailMessage.Subject = subject;
            mailMessage.Body = body;
            mailMessage.IsBodyHtml = true;

            // Add an attachment
            if(streams != null && streams.Count > 0) {
                mailMessage.CC.Add("info@frodling.se");

                for(int i = 0; i < streams.Count; i++) {

                    Attachment attachment = new Attachment(streams[i], new System.Net.Mime.ContentType("text/html; charset=utf-8"));
                    attachment.ContentDisposition!.FileName = fileNames != null && i < fileNames.Count ? fileNames[i] : "Orderbekraftelse.html";
                    mailMessage.Attachments.Add(attachment);
                }
            }

            // Send the mail message
            await smtp.SendMailAsync(mailMessage);
        }
        catch (Exception ex) {

            // Log the exception
            this.Logger.LogError(ex, $"Send email to: {to}");
        }

    } // End of the SendEmail method

    #endregion

} // End of the class