using MongoDB.Driver;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers;

// Product Controller
[Authorize(AuthenticationSchemes = "Customer")]
public class ProductController : Controller {

    #region Variables

    private readonly ILogger<ProductController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CategoryService CategoryService;
    private readonly ProductService ProductService;

    #endregion

    #region Constructors

    // Creates a new instance
    public ProductController(ILogger<ProductController> logger, IOptionsSnapshot<ShopOptions> shopOptions, CategoryService categoryService, ProductService productService) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.CategoryService = categoryService;
        this.ProductService = productService;

    } // End of the constructor

    #endregion

    #region Get methods

    // Get the index page
    // GET: /produkt/chillipeppar
    [Route("/produkt/{name?}")]
    [AllowAnonymous]
    public async Task<IActionResult> Index(string name = "") {

        // Get a product
        ProductModel product = await this.ProductService.GetOneByPageName(name);

        // Make sure that the product not is null
        if(product == null) {
            return NotFound();
        }

        // Update page views and date last viewed
        FilterDefinition<ProductModel> query = Builders<ProductModel>.Filter.Eq("Id", product.Id);
        UpdateDefinition<ProductModel> update = Builders<ProductModel>.Update.Inc("PageViews", 1).CurrentDate("DateLastViewed");
        UpdateResult result = await this.ProductService.UpdateAtomic(query, update);

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = product.Title;
        ViewBag.MetaDescription = product.MetaDescription;
        ViewBag.MetaKeywords = product.MetaKeywords;
        ViewBag.MetaRobots = "index, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/produkt/" + product.PageName;
        ViewBag.CurrentPage = "produkt/" + product.PageName;
        ViewBag.Menu = await this.CategoryService.GetMenu();

        // Get bundle products
        if(product.BundleOfProducts != null && product.BundleOfProducts.Count > 0) {
            product.BundleOfProductsMapping = new Dictionary<ProductItemModel, ProductModel>();
            foreach(ProductItemModel item in product.BundleOfProducts!) {
                ProductModel p = await this.ProductService.GetOneById(item.ProductId!);
                if(p != null) {
                    product.BundleOfProductsMapping.Add(item, p);
                }
            }
        }

        // Get accessories
        IList<ProductModel> accessories = new List<ProductModel>();
        if(product.AccessoryProducts != null) {
            foreach(ProductItemModel item in product.AccessoryProducts) {
                ProductModel p = await this.ProductService.GetOneById(item.ProductId!);
                if(p != null) {
                    if(p.BundleOfProducts != null) {
                        p.BundleOfProductsMapping = new Dictionary<ProductItemModel, ProductModel>();
                        foreach(ProductItemModel b in product.BundleOfProducts!) {
                            ProductModel m = await this.ProductService.GetOneById(b.ProductId!);
                            if(m != null) {
                                p.BundleOfProductsMapping.Add(b, m);
                            }
                        }
                    }
                    accessories.Add(p);
                }
            }
        }

        string queryString = System.Net.WebUtility.UrlDecode(ControllerContext.HttpContext.Request.QueryString.ToString());
        
        
        // Add data to the index view
        ViewBag.Product = product;
        ViewBag.DiscountFactor = 1 - (product.Discount / 100);
        ViewBag.VatFactor = 1 + (product.ValueAddedTax / 100);
        ViewBag.Accessories = accessories;
        ViewBag.CurrentCulture = new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US"));
        ViewBag.StockAvailability = product.GetStockAvailability(product.BundleOfProductsMapping, ViewBag.CurrentCulture);
        ViewBag.QueryParameters = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(queryString);
        
        // Return the view
        return View();

    } // End of the Index method

    #endregion

} // End of the class
