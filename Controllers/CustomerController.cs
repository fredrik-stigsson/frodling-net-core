using System.Text.Json;
using System.Security.Claims;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Helpers;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers;

// Customer controller
[Authorize(AuthenticationSchemes = "Customer")]
public class CustomerController : BaseController {

    #region Variables

    private readonly ILogger<CustomerController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CategoryService CategoryService;
    private readonly CustomerService CustomerService;
    private readonly CommonService CommonService;
    private readonly OrderService OrderService;

    #endregion

    #region Constructors

    // Creates a new instance
    public CustomerController(IRazorViewEngine view_engine, ILogger<CustomerController> logger, IOptionsSnapshot<ShopOptions> ShopOptions, CategoryService categoryService, 
        CustomerService customerService, CommonService commonService, OrderService orderService) : base(view_engine) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = ShopOptions.Value;
        this.CategoryService = categoryService;
        this.CustomerService = customerService;
        this.CommonService = commonService;
        this.OrderService = orderService;

    } // End of the constructor

    #endregion

    #region Authentication methods

    // Get the login page
    // GET: /kund/inloggning
    [Route("/kund/inloggning")]
    [AllowAnonymous]
    public async Task<IActionResult> Login() {

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Logga in";
        ViewBag.MetaDescription = "Här kan du logga in.";
        ViewBag.MetaKeywords = "logga in";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kund/inloggning";
        ViewBag.CurrentPage = "kund/inloggning";
        ViewBag.Menu = await this.CategoryService.GetMenu();
        
        // Return the view
        //return await Task.Run(() => View("/Views/Customer/Login.cshtml"));
        return View("/Views/Customer/Login.cshtml");

    } // End of the Login method

    // Logga in
    // POST: /kund/inloggning
    [HttpPost]
    [Route("/kund/inloggning")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Login(IFormCollection collection) {
        
        // Get the form data
        string email = collection["email"].ToString();
        string password = collection["password"].ToString();

        // Get a customer
        CustomerModel user = await this.CustomerService.GetOneByEmail(email);

        // Check if the email exists and if the password is correct
        if (user != null && await this.CustomerService.ValidatePassword(user, password))
        {
            // Create claims
            ClaimsIdentity identity = new ClaimsIdentity("Customer");
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id.GetValueOrDefault()));
            identity.AddClaim(new Claim("Customer", JsonSerializer.Serialize<CustomerModel>(user)));
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            // Sign in the customer
            await HttpContext.SignInAsync("Customer", principal);

            // Return success
            return Json(data: new ResponseDataModel(true, $"Du har nu loggats in!", "/kund")); 
        }
        else {

            // Return failure
            return Json(data: new ResponseDataModel(false, $"Användarnamnet eller lösenordet är felaktigt!"));
        }

    } // End of the Login method

    // Create account
    // POST: /kund/konto/skapa
    [HttpPost]
    [Route("/kund/konto/skapa")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> CreateAccount(IFormCollection collection) {
        
        // Get the form data
        string email = collection["email"].ToString();
        string password = collection["password"].ToString();

        // Get a customer
        CustomerModel customer = await this.CustomerService.GetOneByEmail(email);

        // Make sure that the customer does not exist
        if(customer == null) {

            // Create a new customer
            customer = new CustomerModel();
            customer.Email = email;
            customer.Password = PasswordHash.CreateHash(password);
            customer.Type = "Private Individual";

            // Add the customer
            await this.CustomerService.Add(customer);

            // Send an email
            await this.CommonService.SendEmail(this, "info@frodling.se", customer!.Email!, "Nytt konto - Frodling.se", "Välkommen till Frodling.se<br /><br />Ett nytt konto har skapats till dig och du kan nu logga in med det lösenord som du har valt.");

            // Return success
            return Json(data: new ResponseDataModel(true, $"Ditt konto har skapats, du kan nu logga in med din e-post och ditt lösenord."));
        }
        else {

            // Return failure
            return Json(data: new ResponseDataModel(false, $"Det finns redan en registrerad kund med angiven e-post, begär ett nytt lösenord om du har glömt bort lösenordet."));
        }

    } // End of the CreateAccount method

    // Forgot password
    // POST: /kund/glomt-losenord
    [HttpPost]
    [Route("/kund/glomt-losenord")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(IFormCollection collection) {
        
        // Get the form data
        string email = collection["email"].ToString();

        // Get a customer
        CustomerModel customer = await this.CustomerService.GetOneByEmail(email);

        // Make sure that the customer does not exist
        if(customer == null) {

            // Return failure
            return Json(data: new ResponseDataModel(false, $"Det finns ingen användare med angiven e-postadress, du kan skapa ett nytt konto om du vill."));       
        }
        else {

            // Generate a new password
            string password = this.CommonService.GenerateRandomString(new Random(), 20);
            customer.Password = PasswordHash.CreateHash(password);

            // Update the customer
            await this.CustomerService.Update(customer.Id.GetValueOrDefault(), customer);

            // Send an email
            await this.CommonService.SendEmail(this, "info@frodling.se", customer.Email.GetValueOrDefault(), "Glömt lösenord - Frodling.se", "Ditt nya lösenord är: <b>" + password + "</b>. Du kan nu logga in för att välja ett nytt lösenord.");

            // Return success
            return Json(data: new ResponseDataModel(true, $"Ett nytt lösenord har skickats till din e-postadress."));
        }

    } // End of the ForgotPassword method

    // Delete a customer
    // Delete: /kund/konto/radera
    [HttpGet, HttpDelete]
    [Route("/kund/konto/radera")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete() {

        // Get signed in customer
        Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Customer")!;
        CustomerModel? customer = claim != null ? JsonSerializer.Deserialize<CustomerModel>(claim.Value) : null;

        // Make sure that a customer is signed in
        if(customer != null) {
            
            // Delete the customer
            await this.CustomerService.Delete(customer.Id!.ToString());

            // Send an email
            await this.CommonService.SendEmail(this, "info@frodling.se", customer.Email.GetValueOrDefault(), "Konto raderat - Frodling.se", "Ditt konto hos frodling.se har raderats, tack för din tid som kund hos oss.");

            // Sign out the customer
            await HttpContext.SignOutAsync("Customer");
        }
        
        // Redirect customer to start page
        return Redirect("/");

    } // End of the delete method

    // Sign out the customer
    // GET: /kund/utloggning
    [HttpGet]
    [Route("/kund/utloggning")]
    public async Task<IActionResult> Logout() {

        // Sign out the customer
        await HttpContext.SignOutAsync("Customer");

        // Redirect the user to the login page
        return RedirectToAction("Login", "Customer");

    } // End of the Logout method

    #endregion

    #region Get methods

    // Get the customer start page
    // GET: /kund
    [HttpGet]
    [Route("/kund")]
    public async Task<IActionResult> Index() {

        // Get the customer
        Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Customer")!;
        CustomerModel? customer = JsonSerializer.Deserialize<CustomerModel>(claim!.Value);

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Lobby";
        ViewBag.MetaDescription = "Du är nu inloggad och kan hitta information om uppgifter som vi har registrerade om dig. Nu kan du uppdatera dina uppgifter, göra nya beställningar och hitta information om tidigare gjorda beställningar.";
        ViewBag.MetaKeywords = "lobby, kund";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kund";
        ViewBag.CurrentPage = "kund";
        ViewBag.Menu = await this.CategoryService.GetMenu();
        ViewBag.Customer = customer;
        
        // Return the view
        return View("/Views/Customer/Index.cshtml");

    } // End of the Index method

    // Get customer edit page
    // GET: /kund/redigera
    [HttpGet]
    [Route("/kund/redigera")]
    public async Task<IActionResult> Edit() {

        // Get signed in customer
        Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Customer")!;
        CustomerModel? customer = claim != null ? JsonSerializer.Deserialize<CustomerModel>(claim.Value) : null;

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Redigera kunduppgifter";
        ViewBag.MetaDescription = "Här kan du redigera dina uppgifter.";
        ViewBag.MetaKeywords = "redigera, kunduppgifter";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kund/redigera";
        ViewBag.CurrentPage = "kund/redigera";
        ViewBag.Menu = await this.CategoryService.GetMenu();
        ViewBag.Customer = customer;
        
        // Return the view
        return View("/Views/Customer/Edit.cshtml");

    } // End of the Edit method

    // Get a list with orders
    // GET: /kund/order
    [HttpGet]
    [Route("/kund/order")]
    public async Task<IActionResult> Orders() {

        // Get signed in customer
        Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Customer")!;
        CustomerModel? customer = JsonSerializer.Deserialize<CustomerModel>(claim!.Value);

        // Make sure that the customer not is null
        if(customer is null) {

            // Redirect to login page
            return Redirect("/kund/inloggning");   
        }

        // Get keywords
        string kw = "";
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("kw") == true) {

            kw = ControllerContext.HttpContext.Request.Query["kw"].ToString();
        }

        // Get the sort field
        string sf = "IssueDate";
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("sf") == true) {
            
            sf = ControllerContext.HttpContext.Request.Query["sf"].ToString();
        }

        // Get the sort order
        string so = "ASC";
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("so") == true) {

            so = ControllerContext.HttpContext.Request.Query["so"].ToString();
        }

        // Get the page size
        Int32 pz = 10;
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("pz") == true) {

            Int32.TryParse(ControllerContext.HttpContext.Request.Query["pz"], out pz);
        }

        // Get the next token
        string next = "";
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("next") == true) {

            next = ControllerContext.HttpContext.Request.Query["next"].ToString();
        }

        // Get orders
        IList<OrderModel>? orders = null;
        if(kw != "") {
            orders = await this.OrderService.GetByCustomerAndSearch(customer!.Id!, kw, sf, so, pz, next);
        }
        else {
            orders = await this.OrderService.GetListByCustomer(customer!.Id!, sf, so, pz, next);
        }
        if(orders is not null) {
            next = orders.Count! > 0 ? orders.Last()!.GetFilterValue(sf) ! : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Ordrar";
        ViewBag.MetaDescription = "Här hittar du alla dina beställningar";
        ViewBag.MetaKeywords = "ordrar, beställningar";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kund/order";
        ViewBag.CurrentPage = "kund/order";
        ViewBag.Menu = await this.CategoryService.GetMenu();
        ViewBag.Orders = orders;
        ViewBag.CurrentCulture = new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US"));
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Customer/Orders.cshtml");

    } // End of the Orders method

    // Skriv ut en order
    // Get: /kund/order/utskrift/sakldfjlsakdf
    [HttpGet]
    [Route("/kund/order/utskrift/{id?}")]
    public async Task<IActionResult> PrintOrder(string id = "") {

        // Get signed in customer
        Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Customer")!;
        CustomerModel? customer = claim != null ? JsonSerializer.Deserialize<CustomerModel>(claim.Value) : null;

        // Get an order by id
        OrderModel Order = await this.OrderService.GetOneById(id);
        CultureInfo CurrentCulture = new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US"));

        // Make sure that the request is valid
        if(customer is null || customer.Id != Order.CustomerId) {

            // Redirect to login page
            return Redirect("/kund/inloggning");   
        }

        // Create view data
        ViewDataDictionary viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
        viewData.Add("DocumentType", "Order");
        viewData.Add("CurrentCulture", CurrentCulture);
        viewData.Add("Order", Order);

        // Get html
        string html = await this.RenderViewToString("/Views/Shared/_Order.cshtml", viewData);
        
        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Orderbekräftelse";
        ViewBag.MetaDescription = "Här kan du förhandsgranska en beställning och även skriva ut en orderbekräftelse.";
        ViewBag.MetaKeywords = "order";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kund/order/utskrift";
        ViewBag.CurrentPage = "kund/order/utskrift";
        ViewBag.Menu = await this.CategoryService.GetMenu();
        ViewBag.Body = "Här kan du förhandsgranska din beställning och även skriva ut en orderbekräftelse.";
        ViewBag.Html = html;
        
        // Return the view
        return View("/Views/Customer/PrintDocument.cshtml");

    } // End of the PrintOrder method

    // Skriv ut en faktura
    // Get: /kund/faktura/utskrift/sakldfjlsakdf
    [HttpGet]
    [Route("/kund/faktura/utskrift/{id?}")]
    public async Task<IActionResult> PrintInvoice(string id = "") {

        // Get signed in customer
        Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Customer")!;
        CustomerModel? customer = claim != null ? JsonSerializer.Deserialize<CustomerModel>(claim.Value) : null;

        // Get an order by id
        OrderModel Order = await this.OrderService.GetOneById(id);
        CultureInfo CurrentCulture = new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US"));

        // Make sure that the request is valid
        if(customer is null || customer.Id != Order.CustomerId) {

            // Redirect to login page
            return Redirect("/kund/inloggning");   
        }

        // Create view data
        ViewDataDictionary viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
        viewData.Add("DocumentType", "Invoice");
        viewData.Add("CurrentCulture", CurrentCulture);
        viewData.Add("Order", Order);

        // Get html
        string html = await this.RenderViewToString("/Views/Shared/_Order.cshtml", viewData);
        
        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Faktura";
        ViewBag.MetaDescription = "Här kan du skriva ut en faktura.";
        ViewBag.MetaKeywords = "faktura";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kund/faktura/utskrift";
        ViewBag.CurrentPage = "kund/faktura/utskrift";
        ViewBag.Menu = await this.CategoryService.GetMenu();
        ViewBag.Body = "Här kan du förhandsgranska och skriva ut din faktura. Har du betalt via PayPal eller en annan tredje part så kan du ha fått en faktura från dem.";
        ViewBag.Html = html;
        
        // Return the view
        return View("/Views/Customer/PrintDocument.cshtml");

    } // End of the PrintInvoice method

    #endregion

    #region Post methods

    // Get orders by keywords
    // Post: /kund/order
    [HttpPost]
    [Route("/kund/order")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Search(IFormCollection data) {

        // Get signed in customer
        Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Customer")!;
        CustomerModel? customer = JsonSerializer.Deserialize<CustomerModel>(claim!.Value);

        // Make sure that the customer not is null
        if(customer is null) {

            // Redirect to login page
            return Redirect("/kund/inloggning");   
        }

        string kw = data["kw"].ToString();
        Int32 pz = Convert.ToInt32(data["pz"]);
        string sf = data["sf"].ToString();
        string so = data["so"].ToString();
        string next = "";

        // Get orders
        IList<OrderModel>? orders = null;
        if(kw != "") {
            orders = await this.OrderService.GetByCustomerAndSearch(customer.Id.GetValueOrDefault(), kw, sf, so, pz, next);
        }
        else {
            orders = await this.OrderService.GetListByCustomer(customer.Id.GetValueOrDefault(), sf, so, pz, next);
        }
        if(orders is not null) {
            next = orders.Count! > 0 ? orders.Last()!.GetFilterValue(sf) ! : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Ordrar";
        ViewBag.MetaDescription = "Här hittar du alla dina ordrar.";
        ViewBag.MetaKeywords = "ordrar";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kund/order";
        ViewBag.CurrentPage = "kund/order";
        ViewBag.Menu = await this.CategoryService.GetMenu();
        ViewBag.Orders = orders;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Customer/Orders.cshtml");
        
    } // End of the Search method

    // Add or update a customer
    // Post: /admin/kund/redigera
    [HttpPost]
    [Route("/kund/redigera")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(IFormCollection data) {

        // Get signed in customer
        Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Customer")!;
        CustomerModel? customer = claim != null ? JsonSerializer.Deserialize<CustomerModel>(claim.Value) : null;

        // Make sure that the customer not is null
        if(customer is null) {

            // Redirect to login page
            return Redirect("/kund/inloggning");   
        }

        // Validate email
        CustomerModel customerOnEmail = await this.CustomerService.GetOneByEmail(data["Email"].ToString());
        if (customerOnEmail != null && customer.Id != customerOnEmail.Id){
            return Redirect("/kund/redigera"); 
        }

        // Update a customer
        bool deviating_invoice_address = Convert.ToBoolean(data["DeviatingInvoiceAddress"]);
        customer.Email = data["Email"].ToString();
        if(data["Password"] != "") {
            customer.Password = PasswordHash.CreateHash(data["Password"].ToString());
        }
        customer.Type = data["Type"].ToString();
        customer.PersonId = data["PersonId"].ToString();
        customer.VatNumber = data["VatNumber"].ToString();
        customer.ContactName = data["ContactName"].ToString();
        customer.PhoneNumber = data["PhoneNumber"].ToString();
        customer.DeliveryAddress = new AddressModel {
            Name = data["DeliveryAddressName"].ToString(),
            Line1 = data["DeliveryAddressLine1"].ToString(),
            Line2 = data["DeliveryAddressLine2"].ToString(),
            PostCode = data["DeliveryAddressPostCode"].ToString(),
            City = data["DeliveryAddressCity"].ToString(),
            CountryCode = data["DeliveryAddressCountryCode"].ToString()
        };
        if(deviating_invoice_address == true) {
            customer.InvoiceAddress = new AddressModel {
                Name = data["InvoiceAddressName"].ToString() != "" ? data["InvoiceAddressName"].ToString() : data["DeliveryAddressName"].ToString(),
                Line1 = data["InvoiceAddressLine1"].ToString() != "" ? data["InvoiceAddressLine1"].ToString() : data["DeliveryAddressLine1"].ToString(),
                Line2 = data["InvoiceAddressLine2"].ToString(),
                PostCode = data["InvoiceAddressPostCode"].ToString() != "" ? data["InvoiceAddressPostCode"].ToString() : data["DeliveryAddressPostCode"].ToString(),
                City = data["InvoiceAddressCity"].ToString() != "" ? data["InvoiceAddressCity"].ToString() : data["DeliveryAddressCity"].ToString(),
                CountryCode = data["InvoiceAddressCountryCode"].ToString() != "" ? data["InvoiceAddressCountryCode"].ToString() : data["DeliveryAddressCountryCode"].ToString()        
            };
        }
        else {
            customer.InvoiceAddress = customer.DeliveryAddress;
        }
        customer.Newsletter = Convert.ToBoolean(data["Newsletter"].ToString());

        // Update the customer
        await this.CustomerService.Update(customer.Id.GetValueOrDefault(), customer);

        // Update the claim
        await HttpContext.SignOutAsync("Customer");
        ClaimsIdentity identity = new ClaimsIdentity("Customer");
        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, customer.Id.GetValueOrDefault()));
        identity.AddClaim(new Claim("Customer", JsonSerializer.Serialize<CustomerModel>(customer)));
        ClaimsPrincipal principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync("Customer", principal);

        // Redirect to the start page
        return Redirect("/kund");

    } // End of the Edit method

    #endregion

    #region Validation methods

    // Validate an email
    // Post: /kund/validera/epost
    [HttpPost]
    [Route("/kund/validera/epost")]
    public async Task<IActionResult> VerifyEmail(IFormCollection data) {

        // Get form data
        string id = data["id"].ToString();
        string email = data["Email"].ToString();

        // Get a customer on email
        CustomerModel customer = await this.CustomerService.GetOneByEmail(email);

        // Check if the email exists already
        if (customer != null && id != customer.Id)
        {
            return Ok(false);
        }

        // Return a success response
        return Ok(true);

    } // End of the VerifyEmail method

    #endregion

} // End of the class