using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers.Admin;

// Admin Administrator Controller
[Authorize(AuthenticationSchemes = "Administrator")]
public class SettingsController : Controller {

    #region Variables

    private readonly ILogger<SettingsController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CommonService CommonService;
    private readonly IWebHostEnvironment HostingEnvironment;
    private readonly string Directory;

    #endregion

    #region Constructors

    // Creates a new instance
    public SettingsController(ILogger<SettingsController> logger, IOptionsSnapshot<ShopOptions> shopOptions, CommonService commonService, 
        IWebHostEnvironment hostingEnvironment) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.CommonService = commonService;
        this.HostingEnvironment = hostingEnvironment;
        this.Directory = this.HostingEnvironment.ContentRootPath;
        
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the index page
    // GET: /admin/installningar
    [Route("/admin/installningar")]
    [HttpGet]
    public async Task<IActionResult> Index() {

        // Load application settings
        AppSettings? appSettings = null;
        
        if(System.IO.File.Exists(this.Directory + "/appsettings." + this.HostingEnvironment.EnvironmentName + ".json")) {
            appSettings = JsonSerializer.Deserialize<AppSettings>(await System.IO.File.ReadAllTextAsync(this.Directory + "/appsettings." + this.HostingEnvironment.EnvironmentName + ".json", System.Text.Encoding.UTF8));
        }
        else if (System.IO.File.Exists(this.Directory + "/appsettings.json")) {
            appSettings = JsonSerializer.Deserialize<AppSettings>(await System.IO.File.ReadAllTextAsync(this.Directory + "/appsettings.json", System.Text.Encoding.UTF8));
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Redigera inställning";
        ViewBag.MetaDescription = "Här kan du redigera inställningarna för e-butiken.";
        ViewBag.MetaKeywords = "inställningar";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/installningar";
        ViewBag.CurrentPage = "installningar";
        ViewBag.AppSettings = appSettings;
        
        // Return the view
        return View("/Views/Admin/Settings/Index.cshtml");

    } // End of the Index method

    #endregion

    #region Post methods

    // Add or update settings
    // Post: /admin/installningar
    [HttpPost]
    [Route("/admin/installningar")]
    public async Task<IActionResult> Index(IFormCollection data) {

        // Load application settings
        AppSettings? appSettings = null;
        if(System.IO.File.Exists(this.Directory + "/appsettings." + this.HostingEnvironment.EnvironmentName + ".json")) {
            appSettings = JsonSerializer.Deserialize<AppSettings>(await System.IO.File.ReadAllTextAsync(this.Directory + "/appsettings." + this.HostingEnvironment.EnvironmentName + ".json", System.Text.Encoding.UTF8));
        }
        else if (System.IO.File.Exists(this.Directory + "/appsettings.json")) {
            appSettings = JsonSerializer.Deserialize<AppSettings>(await System.IO.File.ReadAllTextAsync(this.Directory + "/appsettings.json", System.Text.Encoding.UTF8));
        }
        
        // Edit general options
        appSettings!.ShopOptions!.GeneralOptions!.Name = data["GeneralOptions.Name"].ToString();
        appSettings!.ShopOptions!.GeneralOptions!.BaseUrl = data["GeneralOptions.BaseUrl"].ToString();
        appSettings!.ShopOptions!.GeneralOptions!.FrontendCulture = data["GeneralOptions.FrontendCulture"].ToString();
        appSettings!.ShopOptions!.GeneralOptions!.BackendCulture = data["GeneralOptions.BackendCulture"].ToString();
        appSettings!.ShopOptions!.GeneralOptions!.ClosedForVacation = this.CommonService.ParseValidDateTime(data["GeneralOptions.ClosedForVacation"].ToString());
        
        appSettings!.ShopOptions!.RedisConnectionString = data["RedisConnectionString"];
        appSettings!.ShopOptions!.CacheExpirationInMinutes = this.CommonService.ParseValidInteger(data["CacheExpirationInMinutes"].ToString(), 0);

        // Edit email options
        appSettings!.ShopOptions!.EmailOptions!.Host = data["EmailOptions.Host"].ToString();
        appSettings!.ShopOptions!.EmailOptions!.Port = this.CommonService.ParseValidInteger(data["EmailOptions.Port"].ToString(), 0);
        appSettings!.ShopOptions!.EmailOptions!.Address = data["EmailOptions.Address"].ToString();
        appSettings!.ShopOptions!.EmailOptions!.Password = data["EmailOptions.Password"].ToString();
        appSettings!.ShopOptions!.EmailOptions!.UseSsl = Convert.ToBoolean(data["EmailOptions.UseSsl"]);

        // Edit paypal options
        appSettings!.ShopOptions!.PayPalOptions!.BaseUri = data["PayPalOptions.BaseUri"].ToString();
        appSettings!.ShopOptions!.PayPalOptions!.ClientId= data["PayPalOptions.ClientId"].ToString();
        appSettings!.ShopOptions!.PayPalOptions!.ClientSecret = data["PayPalOptions.ClientSecret"].ToString();

        // Edit fortnox options
        appSettings!.ShopOptions!.FortnoxOptions!.ClientSecret = data["FortnoxOptions.ClientSecret"].ToString();
        appSettings!.ShopOptions!.FortnoxOptions!.Email = data["FortnoxOptions.Email"].ToString();
        appSettings!.ShopOptions!.FortnoxOptions!.Password = data["FortnoxOptions.Password"].ToString();
        appSettings!.ShopOptions!.FortnoxOptions!.BaseCurrency = data["FortnoxOptions.BaseCurrency"].ToString();
        appSettings!.ShopOptions!.FortnoxOptions!.PriceList = data["FortnoxOptions.PriceList"].ToString();
        appSettings!.ShopOptions!.FortnoxOptions!.PenaltyInterest = this.CommonService.ParseValidDecimal(data["FortnoxOptions.PenaltyInterest"].ToString(), 0M);
        appSettings!.ShopOptions!.FortnoxOptions!.SalesVatTypeSE = data["FortnoxOptions.SalesVatTypeSE"].ToString();
        appSettings!.ShopOptions!.FortnoxOptions!.SalesAccountSE25 = this.CommonService.ParseValidInteger(data["FortnoxOptions.SalesAccountSE25"].ToString(), 1000, 9999);
        appSettings!.ShopOptions!.FortnoxOptions!.SalesAccountSE12 = this.CommonService.ParseValidInteger(data["FortnoxOptions.SalesAccountSE12"].ToString(), 1000, 9999);
        appSettings!.ShopOptions!.FortnoxOptions!.SalesAccountSE6 = this.CommonService.ParseValidInteger(data["FortnoxOptions.SalesAccountSE6"].ToString(), 1000, 9999);
        appSettings!.ShopOptions!.FortnoxOptions!.SalesAccountSE0 = this.CommonService.ParseValidInteger(data["FortnoxOptions.SalesAccountSE0"].ToString(), 1000, 9999);
        appSettings!.ShopOptions!.FortnoxOptions!.SalesAccountSEREVERSEDVAT = this.CommonService.ParseValidInteger(data["FortnoxOptions.SalesAccountSEREVERSEDVAT"].ToString(), 1000, 9999);
        appSettings!.ShopOptions!.FortnoxOptions!.SalesAccountEUVAT = this.CommonService.ParseValidInteger(data["FortnoxOptions.SalesAccountEUVAT"].ToString(), 1000, 9999);
        appSettings!.ShopOptions!.FortnoxOptions!.SalesAccountEUREVERSEDVAT = this.CommonService.ParseValidInteger(data["FortnoxOptions.SalesAccountEUREVERSEDVAT"].ToString(), 1000, 9999);
        appSettings!.ShopOptions!.FortnoxOptions!.SalesAccountEXPORT = this.CommonService.ParseValidInteger(data["FortnoxOptions.SalesAccountEXPORT"].ToString(), 1000, 9999);
        appSettings!.ShopOptions!.FortnoxOptions!.PurchaseAccount = this.CommonService.ParseValidInteger(data["FortnoxOptions.PurchaseAccount"].ToString(), 1000, 9999);
        appSettings!.ShopOptions!.FortnoxOptions!.StockAccount = this.CommonService.ParseValidInteger(data["FortnoxOptions.StockAccount"].ToString(), 1000, 9999);
        appSettings!.ShopOptions!.FortnoxOptions!.StockChangeAccount = this.CommonService.ParseValidInteger(data["FortnoxOptions.StockChangeAccount"].ToString(), 1000, 9999);

        // Write updated settings to the file
        JsonSerializerOptions options = new() {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = true
        };
        await System.IO.File.WriteAllTextAsync(this.Directory + "/appsettings." + this.HostingEnvironment.EnvironmentName + ".json", JsonSerializer.Serialize<AppSettings>(appSettings, options));
        
        // Return the view
        return Redirect("/admin/installningar");

    } // End of the Index method

    // Delete settings
    // Post: /admin/installningar/radera
    [HttpPost, HttpDelete]
    [Route("/admin/installningar/radera")]
    public IActionResult Delete() {

        if(System.IO.File.Exists(this.Directory + "/appsettings." + this.HostingEnvironment.EnvironmentName + ".json")) {
           System.IO.File.Delete(this.Directory + "/appsettings." + this.HostingEnvironment.EnvironmentName + ".json");
        }
        
        // Return json
        return Json(data: new ResponseDataModel(true, $"Alla inställningar har återställts!")); 

    } // End of the delete method

    #endregion

} // End of the class