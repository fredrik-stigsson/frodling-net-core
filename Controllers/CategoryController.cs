using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers;

// Category Controller
[Authorize(AuthenticationSchemes = "Customer")]
public class CategoryController : Controller {

    #region Variables

    private readonly ILogger<CategoryController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CategoryService CategoryService;
    private readonly ProductService ProductService;

    #endregion

    #region Constructors

    // Creates a new instance
    public CategoryController(ILogger<CategoryController> logger,  IOptionsSnapshot<ShopOptions> shopOptions, CategoryService categoryService, ProductService productService) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.CategoryService = categoryService;
        this.ProductService = productService;
        
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the index page
    // GET: /kategori/gronsaksfroer
    [Route("/kategori/{name?}")]
    [AllowAnonymous]
    public async Task<IActionResult> Index(string name = "") {

        // Get a category
        CategoryModel category = await this.CategoryService.GetOneByPageName(name);

        // Make sure that the category not is null
        if(category == null) {
            return NotFound();
        }

        // Update page views and date last viewed
        FilterDefinition<CategoryModel> query = Builders<CategoryModel>.Filter.Eq("Id", category.Id);
        UpdateDefinition<CategoryModel> update = Builders<CategoryModel>.Update.Inc("PageViews", 1).CurrentDate("DateLastViewed");
        UpdateResult result = await this.CategoryService.UpdateAtomic(query, update);

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = category.Title;
        ViewBag.MetaDescription = category.MetaDescription;
        ViewBag.MetaKeywords = category.MetaKeywords;
        ViewBag.MetaRobots = "index, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kategori/" + category.PageName;
        ViewBag.CurrentPage = "kategori/" + category.PageName;
        ViewBag.Menu = await this.CategoryService.GetMenu();

        // Get products
        IList<ProductModel> products = await this.ProductService.GetByFilter<string?>("CategoryId", category.Id);

        // Get bundled products
        foreach(ProductModel product in products) {
            if(product.BundleOfProducts != null) {
                product.BundleOfProductsMapping = new Dictionary<ProductItemModel, ProductModel>();
                foreach(ProductItemModel item in product.BundleOfProducts!) {
                    ProductModel p = await this.ProductService.GetOneById(item.ProductId!);
                    if(p != null) {
                        product.BundleOfProductsMapping.Add(item, p);
                    }
                }
            }
        }
        
        // Add data to the index view
        ViewBag.Category = category;
        ViewBag.Categories = await this.CategoryService.GetByFilter("ParentCategoryId", category.Id);
        ViewBag.Products = products;
        ViewBag.CurrentCulture = new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US"));
        
        // Return the view
        return View();

    } // End of the Index method

    #endregion

} // End of the class
