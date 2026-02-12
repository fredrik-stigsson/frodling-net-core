using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Helpers;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers.Admin;

// Admin Administrator Controller
[Authorize(AuthenticationSchemes = "Administrator")]
public class AdministratorController : Controller {

    #region Variables

    private readonly ILogger<AdministratorController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly AdministratorService AdministratorService;

    #endregion

    #region Constructors

    // Creates a new instance
    public AdministratorController(ILogger<AdministratorController> logger, IOptionsSnapshot<ShopOptions> shopOptions, AdministratorService administratorService) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.AdministratorService = administratorService;
        
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the administrator list page
    // GET: /admin/administrator
    [HttpGet]
    [Route("/admin/administrator")]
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

        // Get administrators
        IList<AdministratorModel>? administrators = null;
        if(kw != "") {
            administrators = await this.AdministratorService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            administrators = await this.AdministratorService.GetList(sf, so, pz, next);
        }
        if(administrators is not null) {
            next = administrators.Count! > 0 ? administrators.Last()!.GetFilterValue(sf) ! : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Administratörer";
        ViewBag.MetaDescription = "Här hittar du alla administratörer.";
        ViewBag.MetaKeywords = "administratörer";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/administrator";
        ViewBag.CurrentPage = "administrator";
        ViewBag.Administrators = administrators;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/Administrator/Index.cshtml");

    } // End of the Index method

    // Get the edit page
    // GET: /admin/administrator/redigera/werwer3dsdsdesf
    [Route("/admin/administrator/redigera/{id?}")]
    [HttpGet]
    public async Task<IActionResult> Edit(string id = "") {

        // Get an administrator by id
        AdministratorModel administrator = await this.AdministratorService.GetOneById(id);

        // Make sure that the administrator not is null
        if(administrator is null) {
            administrator = new AdministratorModel();
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Redigera administratör";
        ViewBag.MetaDescription = "Här kan du skapa en ny administratör eller redigera en befintlig.";
        ViewBag.MetaKeywords = "administratör";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/administrator/redigera";
        ViewBag.CurrentPage = "administrator";
        ViewBag.Administrator = administrator;
        
        // Return the view
        return View("/Views/Admin/Administrator/Edit.cshtml");

    } // End of the Edit method

    #endregion

    #region Post methods

    // Get administrators by keywords
    // Post: /admin/administrator
    [HttpPost]
    [Route("/admin/administrator")]
    public async Task<IActionResult> Search(IFormCollection data) {

        string kw = data["kw"].ToString();
        Int32 pz = Convert.ToInt32(data["pz"]);
        string sf = data["sf"].ToString();
        string so = data["so"].ToString();
        string next = "";

        // Get administrators
        IList<AdministratorModel>? administrators = null;
        if(kw != "") {
            administrators = await this.AdministratorService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            administrators = await this.AdministratorService.GetList(sf, so, pz, next);
        }
        if(administrators is not null) {
            next = administrators.Count! > 0 ? administrators.Last()!.GetFilterValue(sf) ! : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Administratörer";
        ViewBag.MetaDescription = "Här hittar du alla administratörer.";
        ViewBag.MetaKeywords = "administratörer";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/administrator";
        ViewBag.CurrentPage = "administrator";
        ViewBag.Administrators = administrators;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;

        // Return the view
        return View("/Views/Admin/Administrator/Index.cshtml");
        
    } // End of the Search method


    // Add or update an administrator
    // Post: /admin/administrator/redigera
    [HttpPost]
    [Route("/admin/administrator/redigera")]
    public async Task<IActionResult> Edit(IFormCollection data) {

        // Get an administrator by id
        AdministratorModel administrator = await this.AdministratorService.GetOneById(data["Id"].ToString());

        // Make sure that the administrator not is null
        if(administrator is null) {

            // Create a new administrator
            administrator = new AdministratorModel();
            administrator.Password = PasswordHash.CreateHash("debug");
        }

        // Update an administrator
        administrator.Email = data["Email"].ToString();
        if(data["Password"] != "") {
            administrator.Password = PasswordHash.CreateHash(data["Password"].ToString());
        }
        administrator.Role = data["Role"].ToString();
        
        // Save the administrator (Add or Update)
        if(administrator.Id == null) {
            await this.AdministratorService.Add(administrator);
        }
        else {
            await this.AdministratorService.Update(administrator.Id.ToString(), administrator);
        }
        
        // Return the view
        return Redirect("/admin/administrator");

    } // End of the Edit method

    // Delete an administrator
    // Post: /admin/administrator/radera
    [HttpPost, HttpDelete]
    [Route("/admin/administrator/radera")]
    public async Task<IActionResult> Delete(IFormCollection data) {

        // Get form data
        string?[] administrators = data["select"].ToArray();

        // Get count of administrators
        Int32 count = administrators != null ? administrators.Length : 0;

        // Loop administrators to delete
        for(int i = 0; i < count; i++) {

            // Get an administrator by id
            AdministratorModel administrator = await this.AdministratorService.GetOneById(administrators![i].GetValueOrDefault());

            // Make sure that administrator not is null
            if(administrator != null) {

                // Delete the administrator
                await this.AdministratorService.Delete(administrator.Id!.ToString());
            }
        }
        
        // Return the view
        return Json(data: new ResponseDataModel(true, $"Markerade administratörer har tagits bort!")); 

    } // End of the delete method

    #endregion

    #region Validation

    // Validate an email
    // Post: /admin/administrator/validera/epost
    [HttpPost]
    [Route("/admin/administrator/validera/epost")]
    public async Task<IActionResult> VerifyEmail(IFormCollection data) {

        // Get form data
        string id = data["id"].ToString();
        string email = data["Email"].ToString();

        // Get an administrator on email
        AdministratorModel administrator = await this.AdministratorService.GetOneByEmail(email);

        // Check if the email exists already
        if (administrator != null && id != administrator.Id)
        {
            return Ok(false);
        }

        // Return a success response
        return Ok(true);

    } // End of the VerifyEmail method

    #endregion

} // End of the class