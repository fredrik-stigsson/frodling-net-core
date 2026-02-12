using System.Text.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers.Admin;

// Authentication controller
[Authorize(AuthenticationSchemes = "Administrator")]
public class AuthController : Controller {

    #region Variables

    private readonly ILogger<AuthController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CategoryService CategoryService;
    private readonly AdministratorService AdministratorService;

    #endregion

    #region Constructors

    // Creates a new instance
    public AuthController(ILogger<AuthController> logger, IOptionsSnapshot<ShopOptions> shopOptions, CategoryService categoryService, AdministratorService administratorService) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.CategoryService = categoryService;
        this.AdministratorService = administratorService;

    } // End of the constructor

    #endregion

    #region Get methods

    // Get the login page
    // GET: /
    [Route("/admin/auth/login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login() {

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Logga in";
        ViewBag.MetaDescription = "Här kan du logga in.";
        ViewBag.MetaKeywords = "logga in";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/auth/login";
        ViewBag.CurrentPage = "logga-in";
        
        // Return the view
        return await Task.Run(() => View("/Views/Admin/Auth/Login.cshtml"));

    } // End of the Login method

    #endregion

    #region Post methods

    // // Just a test method to add an administrator
    // [HttpPost]
    // [Route("/admin/auth/add")]
    // [AllowAnonymous]
    // public async Task<IActionResult> Add([FromBody]AdministratorModel administratorModel) {

    //     if(administratorModel == null) {
    //         return StatusCode(400, "You must include an administrator in the body!!!!");
    //     }
    //     // Hash the password
    //     administratorModel.Password = PasswordHash.CreateHash(administratorModel.Password!);

    //     // Add an administrator
    //     await this.AdministratorService.Add(administratorModel);

    //     // Return a success response
    //     return Ok(JsonSerializer.Serialize<AdministratorModel>(administratorModel));

    // } // End of the Post method

    // Logga in
    // POST: /admin/auth/login
    [HttpPost]
    [Route("/admin/auth/login")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Login(IFormCollection collection) {
        
        // Get the form data
        string email = collection["email"].ToString();
        string password = collection["password"].ToString();

        // Get the administrator
        AdministratorModel user = await this.AdministratorService.GetOneByEmail(email);

        // Check if the user name exists and if the password is correct
        if (user != null && await this.AdministratorService.ValidatePassword(user, password))
        {
            // Create claims
            ClaimsIdentity identity = new ClaimsIdentity("Administrator");
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id.GetValueOrDefault()));
            identity.AddClaim(new Claim(ClaimTypes.Role, user.Role.GetValueOrDefault()));
            identity.AddClaim(new Claim("Administrator", JsonSerializer.Serialize<AdministratorModel>(user)));
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            // Sign in the administrator
            await HttpContext.SignInAsync("Administrator", principal);

            // Return success
            return Json(data: new ResponseDataModel(true, $"Du har nu loggats in!", "/admin/kategori")); 
        }
        else {

            // Return failure
            return Json(data: new ResponseDataModel(false, $"Användarnamnet eller lösenordet är felaktigt!"));
        }

    } // End of the Login method

    // Sign out the user
    // GET: /admin/auth/logout
    [HttpGet]
    [Route("/admin/auth/logout")]
    public async Task<IActionResult> logout() {

        // Sign out the administrator
        await HttpContext.SignOutAsync("Administrator");

        // Redirect the user to the login page
        return RedirectToAction("login", "Auth");

    } // End of the logout method

    #endregion

} // End of the class