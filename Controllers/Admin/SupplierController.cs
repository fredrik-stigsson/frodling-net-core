using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Helpers;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers.Admin;

// Admin Supplier Controller
[Authorize(AuthenticationSchemes = "Administrator")]
public class SupplierController : Controller {

    #region Variables

    private readonly ILogger<SupplierController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly SupplierService SupplierService;
    private readonly CommonService CommonService;

    #endregion

    #region Constructors

    // Creates a new instance
    public SupplierController(ILogger<SupplierController> logger, IOptionsSnapshot<ShopOptions> shopOptions, SupplierService supplierService, CommonService commonService) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.SupplierService = supplierService;
        this.CommonService = commonService;
        
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the supplier list page
    // GET: /admin/leverantor
    [HttpGet]
    [Route("/admin/leverantor")]
    public async Task<IActionResult> Index() {

        // Get keywords
        string kw = "";
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("kw") == true) {

            kw = ControllerContext.HttpContext.Request.Query["kw"].ToString();
        }

        // Get the sort field
        string sf = "Name";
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

        // Get suppliers
        IList<SupplierModel>? suppliers = null;
        if(kw != "") {
            suppliers = await this.SupplierService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            suppliers = await this.SupplierService.GetList(sf, so, pz, next);
        }
        if(suppliers is not null) {
            next = suppliers.Count! > 0 ? suppliers.Last()!.GetFilterValue(sf) ! : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Leverantörer";
        ViewBag.MetaDescription = "Här hittar du alla leverantörer.";
        ViewBag.MetaKeywords = "leverantörer";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/leverantor";
        ViewBag.CurrentPage = "leverantor";
        ViewBag.Suppliers = suppliers;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/Supplier/Index.cshtml");

    } // End of the Index method

    // Get the edit page
    // GET: /admin/leverantor/redigera/werwer3dsdsdesf
    [Route("/admin/leverantor/redigera/{id?}")]
    [HttpGet]
    public async Task<IActionResult> Edit(string id = "") {

        // Get a supplier by id
        SupplierModel supplier = await this.SupplierService.GetOneById(id);

        // Make sure that the supplier not is null
        if(supplier is null) {
            supplier = new SupplierModel();
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Redigera leverantör";
        ViewBag.MetaDescription = "Här kan du skapa en ny leverantör eller redigera en befintlig.";
        ViewBag.MetaKeywords = "leverantör";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/leverantor/redigera";
        ViewBag.CurrentPage = "leverantor";
        ViewBag.Supplier = supplier;
        
        // Return the view
        return View("/Views/Admin/Supplier/Edit.cshtml");

    } // End of the Edit method

    #endregion

    #region Post methods

    // Get suppliers by keywords
    // Post: /admin/leverantor
    [HttpPost]
    [Route("/admin/leverantor")]
    public async Task<IActionResult> Search(IFormCollection data) {

        string kw = data["kw"].ToString();
        Int32 pz = Convert.ToInt32(data["pz"]);
        string sf = data["sf"].ToString();
        string so = data["so"].ToString();
        string next = "";

        // Get suppliers
        IList<SupplierModel>? suppliers = null;
        if(kw != "") {
            suppliers = await this.SupplierService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            suppliers = await this.SupplierService.GetList(sf, so, pz, next);
        }
        if(suppliers is not null) {
            next = suppliers.Count! > 0 ? suppliers.Last()!.GetFilterValue(sf) ! : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Leverantörer";
        ViewBag.MetaDescription = "Här hittar du alla leverantörer.";
        ViewBag.MetaKeywords = "leverantörer";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/leverantor";
        ViewBag.CurrentPage = "leverantor";
        ViewBag.Suppliers = suppliers;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;

        // Return the view
        return View("/Views/Admin/Supplier/Index.cshtml");
        
    } // End of the Search method

    // Add or update a supplier
    // Post: /admin/leverantor/redigera
    [HttpPost]
    [Route("/admin/leverantor/redigera")]
    public async Task<IActionResult> Edit(IFormCollection data) {

        // Get a supplier by id
        SupplierModel supplier = await this.SupplierService.GetOneById(data["Id"].ToString());

        // Make sure that the supplier not is null
        if(supplier is null) {

            // Create a new supplier
            supplier = new SupplierModel();
        }

        // Update a supplier
        supplier.Name = data["Name"].ToString();
        supplier.PersonId = data["PersonId"].ToString();
        supplier.Email = data["Email"].ToString();
        supplier.ContactName = data["ContactName"].ToString();
        supplier.PhoneNumber = data["PhoneNumber"].ToString();
        supplier.Website = data["Website"].ToString();
        supplier.Bank = data["Bank"].ToString();
        supplier.Bankgiro = data["Bankgiro"].ToString();
        supplier.Plusgiro = data["Plusgiro"].ToString();
        supplier.Bic = data["Bic"].ToString();
        supplier.Iban = data["Iban"].ToString();
        supplier.CurrencyCode = data["CurrencyCode"].ToString();
        supplier.PreDefinedAccount = data["PreDefinedAccount"].ToString();
        supplier.TermsOfPayment = data["TermsOfPayment"].ToString();
        supplier.VatType = data["VatType"].ToString();
        supplier.VatNumber = data["VatNumber"].ToString();
        supplier.OurReference = data["OurReference"].ToString();
        supplier.OurCustomerNumber = data["OurCustomerNumber"].ToString();
        supplier.Comment = data["Comment"].ToString();
        supplier.InvoiceAddress = new AddressModel {
            Name = data["InvoiceAddressName"].ToString(),
            Line1 = data["InvoiceAddressLine1"].ToString(),
            Line2 = data["InvoiceAddressLine2"].ToString(),
            PostCode = data["InvoiceAddressPostCode"].ToString(),
            City = data["InvoiceAddressCity"].ToString(),
            CountryCode = data["InvoiceAddressCountryCode"].ToString()
            
        };
        supplier.DeliveryAddress = new AddressModel {
            Name = data["DeliveryAddressName"].ToString(),
            Line1 = data["DeliveryAddressLine1"].ToString(),
            Line2 = data["DeliveryAddressLine2"].ToString(),
            PostCode = data["DeliveryAddressPostCode"].ToString(),
            City = data["DeliveryAddressCity"].ToString(),
            CountryCode = data["DeliveryAddressCountryCode"].ToString()
        };

        // Save the supplier (Add or Update)
        if(supplier.Id == null) {
            await this.SupplierService.Add(supplier);
        }
        else {
            await this.SupplierService.Update(supplier.Id.ToString(), supplier);
        }
        
        // Return the view
        return Redirect("/admin/leverantor");

    } // End of the Edit method

    // Delete suppliers
    // Post: /admin/leverantor/radera
    [HttpPost, HttpDelete]
    [Route("/admin/leverantor/radera")]
    public async Task<IActionResult> Delete(IFormCollection data) {

        // Get form data
        string?[] suppliers = data["select"].ToArray();

        // Get count of suppliers
        Int32 count = suppliers != null ? suppliers.Length : 0;

        // Loop suppliers to delete
        for(int i = 0; i < count; i++) {

            // Get a supplier by id
            SupplierModel supplier = await this.SupplierService.GetOneById(suppliers![i].GetValueOrDefault());

            // Make sure that supplier not is null
            if(supplier != null) {

                // Delete the supplier
                await this.SupplierService.Delete(supplier.Id!.ToString());
            }
        }
        
        // Return the view
        return Json(data: new ResponseDataModel(true, $"Markerade leverantörer har tagits bort!")); 

    } // End of the delete method

    #endregion

    #region Validation

    // Validate an email
    // Post: /admin/leverantor/validera/epost
    [HttpPost]
    [Route("/admin/leverantor/validera/epost")]
    public async Task<IActionResult> VerifyEmail(IFormCollection data) {

        // Get form data
        string id = data["id"].ToString();
        string email = data["Email"].ToString();

        // Get a supplier on email
        SupplierModel supplier = await this.SupplierService.GetOneByEmail(email);

        // Check if the email exists already
        if (supplier != null && id != supplier.Id)
        {
            return Ok(false);
        }

        // Return a success response
        return Ok(true);

    } // End of the VerifyEmail method

    #endregion

} // End of the class