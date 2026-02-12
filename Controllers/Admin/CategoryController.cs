using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers.Admin;

// Admin Category Controller
[Authorize(AuthenticationSchemes = "Administrator")]
public class CategoryController : Controller {

    #region Variables

    private readonly ILogger<CategoryController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CategoryService CategoryService;
    private readonly IWebHostEnvironment HostingEnvironment;
    private readonly string ImageDirectory;

    #endregion

    #region Constructors

    // Creates a new instance
    public CategoryController(ILogger<CategoryController> logger, IOptionsSnapshot<ShopOptions> shopOptions, 
        CategoryService categoryService, IWebHostEnvironment hostingEnvironment) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.CategoryService = categoryService;
        this.HostingEnvironment = hostingEnvironment;
        this.ImageDirectory = this.HostingEnvironment.WebRootPath + "/upload/category";
        
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the category list page
    // GET: /admin/kategori
    [HttpGet]
    [Route("/admin/kategori")]
    public async Task<IActionResult> Index() {

        // Get keywords
        string kw = "";
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("kw") == true) {

            kw = ControllerContext.HttpContext.Request.Query["kw"].ToString();
        }

        // Get the sort field
        string sf = "Title";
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

        // Get categories
        IList<CategoryModel>? categories = null;
        if(kw != "") {
            categories = await this.CategoryService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            categories = await this.CategoryService.GetList(sf, so, pz, next);
        }
        if(categories is not null) {
            next = categories.Count! > 0 ? categories.Last()!.GetFilterValue(sf) : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Kategorier";
        ViewBag.MetaDescription = "Här hittar du alla kategorier.";
        ViewBag.MetaKeywords = "kategorier";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/kategori";
        ViewBag.CurrentPage = "kategori";
        ViewBag.Categories = categories;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/Category/Index.cshtml");

    } // End of the Index method

    // Get the edit page
    // GET: /admin/kategori/redigera/werwer3dsdsdesf
    [Route("/admin/kategori/redigera/{id?}")]
    [HttpGet]
    public async Task<IActionResult> Edit(string id = "") {

        // Get a category by id
        CategoryModel category = await this.CategoryService.GetOneById(id);

        // Make sure that the category not is null
        if(category is null) {
            category = new CategoryModel();
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Redigera kategori";
        ViewBag.MetaDescription = "Här kan du skapa en ny kategori eller redigera en befintlig.";
        ViewBag.MetaKeywords = "kategori";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/kategori/redigera";
        ViewBag.CurrentPage = "kategori";
        ViewBag.Categories = await this.CategoryService.GetMenu();
        ViewBag.Category = category;
        
        // Return the view
        return View("/Views/Admin/Category/Edit.cshtml");

    } // End of the Edit method

    #endregion

    #region Post methods

    // Get categories by keywords
    // Post: /admin/kategori
    [HttpPost]
    [Route("/admin/kategori")]
    public async Task<IActionResult> Search(IFormCollection data) {

        string kw = data["kw"].ToString();
        Int32 pz = Convert.ToInt32(data["pz"]);
        string sf = data["sf"].ToString();
        string so = data["so"].ToString();
        string next = "";

        // Get categories
        IList<CategoryModel>? categories = null;
        if(kw != "") {
            categories = await this.CategoryService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            categories = await this.CategoryService.GetList(sf, so, pz, next);
        }
        if(categories is not null) {
            next = categories.Count! > 0 ? categories.Last()!.GetFilterValue(sf) : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Kategorier";
        ViewBag.MetaDescription = "Här hittar du alla kategorier.";
        ViewBag.MetaKeywords = "kategorier";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/kategori";
        ViewBag.CurrentPage = "kategori";
        ViewBag.Categories = categories;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/Category/Index.cshtml");
        
    } // End of the Search method


    // Add or update a category
    // Post: /admin/kategori/redigera
    [HttpPost]
    [Route("/admin/kategori/redigera")]
    public async Task<IActionResult> Edit(IFormCollection data) {

        // Get a category by id
        CategoryModel category = await this.CategoryService.GetOneById(data["Id"].ToString());

        // Make sure that the category not is null
        if(category is null) {

            // Create a new category
            category = new CategoryModel();
            category.DateAdded = DateTime.UtcNow;
            category.DateLastViewed = DateTime.UtcNow;
            category.PageViews = 0;
            category.AdditionalImages = new List<string>();         
        }

        // Update category
        category.Title = data["Title"].ToString();
        category.Body = data["Body"].ToString();
        category.MetaDescription = data["MetaDescription"].ToString();
        category.MetaKeywords = data["MetaKeywords"].ToString();
        category.PageName = data["PageName"].ToString();
        category.DateUpdated = DateTime.UtcNow;
        if(data["ParentCategoryId"] != "null") {
            category.ParentCategoryId = data["ParentCategoryId"].ToString();
        }
        else {
            category.ParentCategoryId = null;
        }
        
        // Create image directory if it does not exist
        System.IO.Directory.CreateDirectory(this.ImageDirectory);

        // Get files to delete
        string?[] images_to_delete = data["DeleteImage"].ToArray();
        Int32 count = images_to_delete != null ? images_to_delete.Length : 0;
        for (int i = 0; i < count; i++) {
            if(System.IO.File.Exists(this.ImageDirectory + "/" + images_to_delete![i])) {
                System.IO.File.Delete(this.ImageDirectory + "/" + images_to_delete![i]);
            }

            if(category.MainImage == images_to_delete![i]) {
                category.MainImage = null;
            }
            else if (category.AdditionalImages != null) {
                category.AdditionalImages.Remove(images_to_delete![i].GetValueOrDefault());
            }
        }

        // Save files
        foreach (IFormFile file in data.Files) {
            
            // Make sure that the file has som size
            if (file.Length > 0) {

                // Create a guid
                string filename = Guid.NewGuid().ToString() + ".webp";

                // Save file names
                if(file.Name == "MainImage") {
                    category.MainImage = filename;
                }
                else {
                    category.AdditionalImages!.Add(filename);
                }

                // Save the file to disk
                using (var image = Image.Load(file.OpenReadStream())) {

                    //image.Mutate(c => c.Resize(30, 30));
                    var encoder = new SixLabors.ImageSharp.Formats.Webp.WebpEncoder{Quality = 50};
                    image.SaveAsWebp(this.ImageDirectory + "/" + filename, encoder);
                }
                
                // Save the file to disk
                // using (Stream fileStream = new FileStream(Path.Combine(directory, filename), FileMode.Create)) {
                //     await file.CopyToAsync(fileStream);
                // }
            }
        }

        // Save the category (Add or Update)
        if(category.Id == null) {
            await this.CategoryService.Add(category);
        }
        else {
            await this.CategoryService.Update(category.Id.ToString(), category);
        }
        
        // Return the view
        return Redirect("/admin/kategori");

    } // End of the Edit method

    // Delete a category
    // Post: /admin/kategori/radera
    [HttpPost, HttpDelete]
    [Route("/admin/kategori/radera")]
    public async Task<IActionResult> Delete(IFormCollection data) {

        // Get form data
        string?[] categories = data["select"].ToArray();

        // Get count of categories
        Int32 count = categories != null ? categories.Length : 0;

        // Loop categories to delete
        for(int i = 0; i < count; i++) {

            // Get a category by id
            CategoryModel category = await this.CategoryService.GetOneById(categories![i].GetValueOrDefault());

            // Make sure that category not is null
            if(category != null) {

                // Delete main image
                if(System.IO.File.Exists(this.ImageDirectory + "/" + category.MainImage!)) {
                    System.IO.File.Delete(this.ImageDirectory + "/" + category.MainImage!);
                }

                // Delete additional images
                if(category.AdditionalImages != null) {
                    foreach(string name in category.AdditionalImages) {
                        if(System.IO.File.Exists(this.ImageDirectory + "/" + name)) {
                            System.IO.File.Delete(this.ImageDirectory + "/" + name);
                        }
                    }
                }
                
                // Delete the category
                await this.CategoryService.Delete(category.Id!.ToString());
            }
        }
        
        // Return the view
        return Json(data: new ResponseDataModel(true, $"Markerade kategorier har tagits bort!")); 

    } // End of the delete method

    #endregion

    #region Validation

    // Validate a page name
    // Post: /admin/kategori/validera/sidnamn
    [HttpPost]
    [Route("/admin/kategori/validera/sidnamn")]
    public async Task<IActionResult> VerifyPageName(IFormCollection data) {

        // Get form data
        string id = data["id"].ToString();
        string name = data["PageName"].ToString();

        // Get a category on page name
        CategoryModel category = await this.CategoryService.GetOneByPageName(name);

        // Check if the page name exists already
        if (category != null && id != category.Id)
        {
            return Ok(false);
        }

        // Return a success response
        return Ok(true);

    } // End of the VerifyPageName method

    #endregion

} // End of the class