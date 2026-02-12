using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Helpers;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers.Admin;

// Admin Customer Controller
[Authorize(AuthenticationSchemes = "Administrator")]
public class CustomerController : Controller {

    #region Variables

    private readonly ILogger<CustomerController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CustomerService CustomerService;
    private readonly CommonService CommonService;

    #endregion

    #region Constructors

    // Creates a new instance
    public CustomerController(ILogger<CustomerController> logger, IOptionsSnapshot<ShopOptions> shopOptions, CustomerService customerService, CommonService commonService) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.CustomerService = customerService;
        this.CommonService = commonService;
        
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the customer list page
    // GET: /admin/kund
    [HttpGet]
    [Route("/admin/kund")]
    public async Task<IActionResult> Index() {

        // Get keywords
        string kw = "";
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("kw") == true) {

            kw = ControllerContext.HttpContext.Request.Query["kw"].ToString();
        }

        // Get the sort field
        string sf = "Email";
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

        // Get customers
        IList<CustomerModel>? customers = null;
        if(kw != "") {
            customers = await this.CustomerService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            customers = await this.CustomerService.GetList(sf, so, pz, next);
        }
        if(customers is not null) {
            next = customers.Count! > 0 ? customers.Last()!.GetFilterValue(sf) ! : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Kunder";
        ViewBag.MetaDescription = "Här hittar du alla kunder.";
        ViewBag.MetaKeywords = "kunder";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/kund";
        ViewBag.CurrentPage = "kund";
        ViewBag.Customers = customers;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/Customer/Index.cshtml");

    } // End of the Index method

    // Get the edit page
    // GET: /admin/kund/redigera/werwer3dsdsdesf
    [Route("/admin/kund/redigera/{id?}")]
    [HttpGet]
    public async Task<IActionResult> Edit(string id = "") {

        // Get a customer by id
        CustomerModel customer = await this.CustomerService.GetOneById(id);

        // Make sure that the customer not is null
        if(customer is null) {
            customer = new CustomerModel();
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Redigera kund";
        ViewBag.MetaDescription = "Här kan du skapa en ny kund eller redigera en befintlig.";
        ViewBag.MetaKeywords = "kund";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/kund/redigera";
        ViewBag.CurrentPage = "kund";
        ViewBag.Customer = customer;
        
        // Return the view
        return View("/Views/Admin/Customer/Edit.cshtml");

    } // End of the Edit method

    #endregion

    #region Post methods

    // Get customers by keywords
    // Post: /admin/kund
    [HttpPost]
    [Route("/admin/kund")]
    public async Task<IActionResult> Search(IFormCollection data) {

        string kw = data["kw"].ToString();
        Int32 pz = Convert.ToInt32(data["pz"]);
        string sf = data["sf"].ToString();
        string so = data["so"].ToString();
        string next = "";

        // Get customers
        IList<CustomerModel>? customers = null;
        if(kw != "") {
            customers = await this.CustomerService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            customers = await this.CustomerService.GetList(sf, so, pz, next);
        }
        if(customers is not null) {
            next = customers.Count! > 0 ? customers.Last()!.GetFilterValue(sf) ! : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Kunder";
        ViewBag.MetaDescription = "Här hittar du alla kunder.";
        ViewBag.MetaKeywords = "kunder";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/kund";
        ViewBag.CurrentPage = "kund";
        ViewBag.Customers = customers;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;

        // Return the view
        return View("/Views/Admin/Customer/Index.cshtml");
        
    } // End of the Search method

    // Add or update a customer
    // Post: /admin/kund/redigera
    [HttpPost]
    [Route("/admin/kund/redigera")]
    public async Task<IActionResult> Edit(IFormCollection data) {

        // Get a customer by id
        CustomerModel customer = await this.CustomerService.GetOneById(data["Id"].ToString());

        // Make sure that the customer not is null
        if(customer is null) {

            // Create a new customer
            customer = new CustomerModel();
            customer.Password = PasswordHash.CreateHash("debug");
        }

        // Update a customer
        customer.Email = data["Email"].ToString();
        if(data["Password"] != "") {
            customer.Password = PasswordHash.CreateHash(data["Password"].ToString());
        }
        customer.Type = data["Type"].ToString();
        customer.PersonId = data["PersonId"].ToString();
        customer.VatNumber = data["VatNumber"].ToString();
        customer.ContactName = data["ContactName"].ToString();
        customer.PhoneNumber = data["PhoneNumber"].ToString();
        customer.InvoiceAddress = new AddressModel {
            Name = data["InvoiceAddressName"].ToString(),
            Line1 = data["InvoiceAddressLine1"].ToString(),
            Line2 = data["InvoiceAddressLine2"].ToString(),
            PostCode = data["InvoiceAddressPostCode"].ToString(),
            City = data["InvoiceAddressCity"].ToString(),
            CountryCode = data["InvoiceAddressCountryCode"].ToString()
            
        };
        customer.DeliveryAddress = new AddressModel {
            Name = data["DeliveryAddressName"].ToString(),
            Line1 = data["DeliveryAddressLine1"].ToString(),
            Line2 = data["DeliveryAddressLine2"].ToString(),
            PostCode = data["DeliveryAddressPostCode"].ToString(),
            City = data["DeliveryAddressCity"].ToString(),
            CountryCode = data["DeliveryAddressCountryCode"].ToString()
        };
        customer.Newsletter = Convert.ToBoolean(data["Newsletter"]);

        // Save the customer (Add or Update)
        if(customer.Id == null) {
            await this.CustomerService.Add(customer);
        }
        else {
            await this.CustomerService.Update(customer.Id.ToString(), customer);
        }
        
        // Return the view
        return Redirect("/admin/kund");

    } // End of the Edit method

    // Delete a customer
    // Post: /admin/kund/radera
    [HttpPost, HttpDelete]
    [Route("/admin/kund/radera")]
    public async Task<IActionResult> Delete(IFormCollection data) {

        // Get form data
        string?[] customers = data["select"].ToArray();

        // Get count of customers
        Int32 count = customers != null ? customers.Length : 0;

        // Loop customers to delete
        for(int i = 0; i < count; i++) {

            // Get a customer by id
            CustomerModel customer = await this.CustomerService.GetOneById(customers![i].GetValueOrDefault());

            // Make sure that customer not is null
            if(customer != null) {

                // Delete the customer
                await this.CustomerService.Delete(customer.Id!.ToString());
            }
        }
        
        // Return the view
        return Json(data: new ResponseDataModel(true, $"Markerade kunder har tagits bort!")); 

    } // End of the delete method

    #endregion

    #region Validation

    // Validate an email
    // Post: /admin/kund/validera/epost
    [HttpPost]
    [Route("/admin/kund/validera/epost")]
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