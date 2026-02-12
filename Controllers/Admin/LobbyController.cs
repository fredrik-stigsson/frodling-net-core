using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers.Admin;

// Admin Lobby Controller
[Authorize(AuthenticationSchemes = "Administrator")]
public class LobbyController : Controller {

    #region Variables

    private readonly ILogger<LobbyController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly MongoService MongoService;
    private readonly IWebHostEnvironment HostingEnvironment;

    #endregion

    #region Constructors

    // Creates a new instance
    public LobbyController(ILogger<LobbyController> logger, IOptionsSnapshot<ShopOptions> shopOptions, MongoService mongoService, IWebHostEnvironment hostingEnvironment) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.MongoService = mongoService;
        this.HostingEnvironment = hostingEnvironment;
        
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the main page
    // GET: /admin
    [HttpGet]
    [Route("/admin")]
    public async Task<IActionResult> Index() {

        // Get the administrator
        Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Administrator")!;
        AdministratorModel? administrator = claim != null ? JsonSerializer.Deserialize<AdministratorModel>(claim.Value) : null;

        // Make sure that the administrator not is null
        if(administrator is null) {

            // Redirect to login page
            return Redirect("/admin/auth/login");   
        }
        
        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Lobby";
        ViewBag.MetaDescription = "Här hittar du allmän information och statistik avseende din webbutik.";
        ViewBag.MetaKeywords = "lobby";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin";
        ViewBag.CurrentPage = "lobby";
        ViewBag.Administrator = administrator;
        
        // Return the view
        return await Task.Run(() => View("/Views/Admin/Lobby/Index.cshtml"));

    } // End of the Index method

    // Create Indexes
    // GET: /admin/databas/index
    [HttpGet]
    [Route("/admin/databas/index")]
    public async Task<IActionResult> CreateIndexes() {

        try {

            // Create indexes
            string result = await this.MongoService.CreateIndexes();

            // Return a success response
            return Ok(result);
        }
        catch(Exception ex) {

            return BadRequest(ex.Message);
        }
        
    } // End of the CreateIndexes method

    // Resize images
    // GET: /admin/images/resize
    [HttpGet]
    [Route("/admin/images/resize")]
    public IActionResult ResizeImages() {

        try {

            // Get all images
            string directory = this.HostingEnvironment.WebRootPath + "/upload";
            string[] categories = Directory.GetFiles(directory + "/category");
            string[] products = Directory.GetFiles(directory + "/product");
            string[] images = categories.Concat(products).ToArray();

            // Loop images
            foreach(string file in images) {

                using (Image image = Image.Load(file)) {

                    int width = image.Width / 2;
                    int height = image.Height / 2;
                    image.Mutate(x => x.Resize(371, 371));
                    image.Save(file);
                }

            }

            // Return a success response
            return Ok("Alla bilder har fått ny storlek!");
        }
        catch(Exception ex) {

            return BadRequest(ex.Message);
        }

    } // End of the ResizeImages method
    
    #endregion

} // End of the class