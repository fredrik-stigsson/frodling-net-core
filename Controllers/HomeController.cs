using System.Text;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;
using Annytab.Frodling.Fortnox;

namespace Annytab.Frodling.Controllers;

// Home controller
[Authorize(AuthenticationSchemes = "Customer")]
public class HomeController : BaseController {

    #region Variables

    private readonly ILogger<HomeController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CategoryService CategoryService;
    private readonly ProductService ProductService;
    private readonly CommonService CommonService;
    private readonly ReturnRequestService ReturnRequestService;
    private readonly OrderService OrderService;
    private readonly IWebHostEnvironment HostingEnvironment;
    private readonly FortnoxService FortnoxService;

    #endregion

    #region Constructors

    // Creates a new instance
    public HomeController(IRazorViewEngine view_engine, ILogger<HomeController> logger, IOptionsSnapshot<ShopOptions> shopOptions, CategoryService categoryService, 
        ProductService productService, CommonService commonService, ReturnRequestService returnRequestService, OrderService orderService, 
        IWebHostEnvironment hostingEnvironment, FortnoxService fortnoxService) : base(view_engine) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.CategoryService = categoryService;
        this.ProductService = productService;
        this.CommonService = commonService;
        this.ReturnRequestService = returnRequestService;
        this.OrderService = orderService;
        this.HostingEnvironment = hostingEnvironment;
        this.FortnoxService = fortnoxService;
        
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the index page
    // GET: /
    [Route("/")]
    [AllowAnonymous]
    public async Task<IActionResult> Index() {

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Fröer på nätet sedan 2021";
        ViewBag.MetaDescription = "Välkommen till frodling.se, vi säljer fröer och plantor via nätet. Hoppas du hittar det du letar efter.";
        ViewBag.MetaKeywords = "fröer, plantor, köpa";
        ViewBag.MetaRobots = "index, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se";
        ViewBag.CurrentPage = "startsidan";
        ViewBag.Menu = await this.CategoryService.GetMenu();
        
        // Get featured products
        IList<ProductModel> featured = await this.ProductService.GetByFilter<bool?>("Featured", true);

        // Get bundled products
        foreach(ProductModel product in featured) {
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
        ViewBag.Body = "Välkommen till frodling.se, vi säljer fröer och plantor via nätet. Hoppas du hittar det du letar efter.";
        ViewBag.Categories = await this.CategoryService.GetByFilter<string?>("ParentCategoryId", null);
        ViewBag.Featured = featured;
        ViewBag.CurrentCulture = new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US"));
        
        // Return the view
        return View();

    } // End of the Index method

    // Get the privacy page
    // GET: /integritetspolicy
    [Route("/integritetspolicy")]
    [AllowAnonymous]
    public async Task<IActionResult> Privacy() {

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Integritetspolicy";
        ViewBag.MetaDescription = "Denna integritetspolicy beskriver de personuppgifter som vi samlar in, hur personuppgifterna samlas in, hur personuppgifterna används och dina rättigheter till dina personuppgifter.";
        ViewBag.MetaKeywords = "integritetspolicy, sekretesspolicy, integritet, sekretess";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/integritetspolicy";
        ViewBag.CurrentPage = "integritetspolicy";
        ViewBag.Menu = await this.CategoryService.GetMenu();

        // Return the view
        return View("/Views/Home/Privacy.cshtml");

    } // End of the Privacy method

    // Get the terms of purchase page
    // GET: /kopvillkor
    [Route("/kopvillkor")]
    [AllowAnonymous]
    //[Authorize(Roles = "Administrator")]
    public async Task<IActionResult> TermsOfPurchase() {

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Köpvillkor";
        ViewBag.MetaDescription = "Dessa köpvillkor gäller när du som kund gör beställningar från A Name Not Yet Taken AB på Frodling.se. Dessa köpvillkor är endast tillämpliga för dig som är kund och som gör beställningar via Frodling.se.";
        ViewBag.MetaKeywords = "köpvillkor";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kopvillkor";
        ViewBag.CurrentPage = "kopvillkor";
        ViewBag.Menu = await this.CategoryService.GetMenu();

        // Return the view
        return View("/Views/Home/TermsOfPurchase.cshtml");

    } // End of the TermsOfPurchase method

    // Get the about us page
    // GET: /om-oss
    [Route("/om-oss")]
    [AllowAnonymous]
    public async Task<IActionResult> AboutUs() {

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Om oss";
        ViewBag.MetaDescription = "Vi som driver den här hemsidan är genuint intresserade av att odla olika växter. Vi odlar både hemma och på vår kolonilott i Halmstad. Vårt syfte med den här hemsidan är att sälja fröer och tillbehör till odling.";
        ViewBag.MetaKeywords = "om oss";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/om-oss";
        ViewBag.CurrentPage = "om-oss";
        ViewBag.Menu = await this.CategoryService.GetMenu();

        // Return the view
        return View("/Views/Home/AboutUs.cshtml");

    } // End of the AboutUs method

    // Get the contact us page
    // GET: /kontakta-oss
    [Route("/kontakta-oss")]
    [AllowAnonymous]
    public async Task<IActionResult> ContactUs() {

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Kontakta oss";
        ViewBag.MetaDescription = "Ni kan kontakta oss genom att använda nedanstående kontaktformulär.";
        ViewBag.MetaKeywords = "kontakta oss";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kontakta-oss";
        ViewBag.CurrentPage = "kontakta-oss";
        ViewBag.Menu = await this.CategoryService.GetMenu();

        // Return the view
        return View("/Views/Home/ContactUs.cshtml");

    } // End of the ContactUs method

    // Get the return request page
    // GET: /retur
    [Route("/retur/{id?}")]
    [AllowAnonymous]
    public async Task<IActionResult> ReturnRequest(string id = "") {

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Returbegäran";
        ViewBag.MetaDescription = "Här kan ni göra en begäran om retur för er beställning. Ordernumret hittar ni högst upp i högra hörnet på er orderbekräftelse.";
        ViewBag.MetaKeywords = "retur";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/retur";
        ViewBag.CurrentPage = "retur";
        ViewBag.OrderId = id;
        ViewBag.Menu = await this.CategoryService.GetMenu();

        // Return the view
        return View("/Views/Home/ReturnRequest.cshtml");

    } // End of the ReturnRequest method

    // Get the error page
    // GET: /fel/404
    [HttpGet]
    [Route("/fel/{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> Error(string id = "") {
        
        // Set common data
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Menu = await this.CategoryService.GetMenu();
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.CurrentPage = "fel";
        
        // Set page data
        if(id == "404") {

            // 404: Page not found 401
            ViewBag.Title = "Sidan hittades inte (404)";
            ViewBag.Body = "Sidan som du försökte nå kunde inte hittas. Kan vara så att sidan inte finns ännu.";
            ViewBag.MetaDescription = "Sidan som du försökte nå kunde inte hittas.";
            ViewBag.MetaKeywords = "sidan hittades inte, 404";
            ViewBag.MetaCanonical = "https://www.frodling.se/fel/404";
        }
        else if (id == "401") {

            // 401: Unauthorized
            ViewBag.Title = "Inte auktoriserad (401)";
            ViewBag.Body = "Du har inte behörighet att besöka den här sidan.";
            ViewBag.MetaDescription = "Du har inte behörighet att besöka den här sidan.";
            ViewBag.MetaKeywords = "inte auktoriserad, obehörig, 401";
            ViewBag.MetaCanonical = "https://www.frodling.se/fel/401";
        }
        else {

            // 500: Internal Server Error
            ViewBag.Title = "Serverfel (500)";
            ViewBag.Body = "Vi har ett eller flera problem på vår server.";
            ViewBag.MetaDescription = "Vi har ett eller flera problem på vår server.";
            ViewBag.MetaKeywords = "serverfel, 500";
            ViewBag.MetaCanonical = "https://www.frodling.se/fel/500";
        }

        // Return the view
        return View("/Views/Home/Error.cshtml");

    } // End of the Error method

    // Get a sitemap
    // GET: /sitemap
    [HttpGet]
    [Route("/sitemap")]
    [AllowAnonymous]
    public async Task<IActionResult> Sitemap() { 

        // Write start of document
        string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>";
        xml += "<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" xmlns:image=\"http://www.google.com/schemas/sitemap-image/1.1\" xmlns:video=\"http://www.google.com/schemas/sitemap-video/1.1\">";

        // Set the base url
        string base_url = "https://www.frodling.se";
        
        try {

            // Add static pages
            xml += this.CreateUrlPost(base_url, "1.0", "daily", DateTime.UtcNow);

            // Get categories
            IList<CategoryModel> categories = await this.CategoryService.GetList("Title", "ASC", 100, "");

            // Loop while there is categories
            while(categories.Count > 0) {

                // Loop categories
                foreach(CategoryModel category in categories) {
                    xml += CreateUrlPost(base_url + "/kategori/" + category.PageName, "0.5", "daily", category.DateUpdated.GetValueOrDefault(DateTime.UtcNow));
                }
                
                // Get more categories
                categories = await this.CategoryService.GetList("Title", "ASC", 100, categories.Last()!.GetFilterValue("Title"));
            }

            // Get products
            IList<ProductModel> products = await this.ProductService.GetList("Title", "ASC", 100, "");

            // Loop while there is products
            while(products.Count >  0) {

                // Loop products
                foreach(ProductModel product in products) {
                    xml += CreateUrlPost(base_url + "/produkt/" + product.PageName, "1.0", "daily", product.DateUpdated.GetValueOrDefault(DateTime.UtcNow));
                }

                // Get more products
                products = await this.ProductService.GetList("Title", "ASC", 100, products.Last()!.GetFilterValue("Title"));
            }

            // Write end of document
            xml += "</urlset>";
        }
        catch (Exception ex) {

            this.Logger.LogError(ex, $"Create sitemap");
        }
        
        // Return the sitemap
        return File(Encoding.UTF8.GetBytes(xml), "application/xml; charset=utf-8", "sitemap.xml", true);

    } // End of the Sitemap method

    // Get a google shopping file
    // GET: /google-shopping
    [HttpGet]
    [Route("/google-shopping")]
    [AllowAnonymous]
    public async Task<IActionResult> GoogleShopping() { 

        // Start of file
        string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>";
        xml += "<rss xmlns:g=\"http://base.google.com/ns/1.0\" version=\"2.0\">";
        xml += "<channel>";
        xml += "<title>" + "Frodling.se" + "</title>";
        xml += "<description>" + "Vi säljer fröer och plantor av hög kvalitet till din odling. Vi som driver den här butiken har ett stort intresse av odling, och vi vill gärna dela med av oss av detta till dig." + "</description>";
        xml += "<link>" + "https://www.frodling.se" + "</link>";

        // Set the base url
        string base_url = "https://www.frodling.se";

        // Get products
        IList<ProductModel> products = await this.ProductService.GetList("Title", "ASC", 100, "");

        // Loop while there is products, no loop if we are closed for vacation
        while(products.Count >  0 && this.ShopOptions.GeneralOptions!.ClosedForVacation.GetValueOrDefault() < DateTime.UtcNow) {

            // Loop products
            foreach(ProductModel product in products) {

                // Do not add inactive products and products marked to not be included
                if(product.Inactive.GetValueOrDefault(false) == true || product.VariantData == null || product.NotGoogleShopping.GetValueOrDefault(false) == true) {
                    continue;
                }

                // // Get all variants
                // List<ProductOptionsModel> variants = new List<ProductOptionsModel>();
                // this.ProductService.GetVariantPermutations(new ProductOptionsModel(product), 0, variants, product.Options);

                // Check if this product is a bundle product
                if(product.BundleOfProducts != null && product.BundleOfProducts.Count > 0) {
                    product.BundleOfProductsMapping = new Dictionary<ProductItemModel, ProductModel>();
                    foreach(ProductItemModel item in product.BundleOfProducts!) {
                        ProductModel p = await this.ProductService.GetOneById(item.ProductId!);
                        if(p != null) {
                            product.BundleOfProductsMapping.Add(item, p);
                        }
                    }
                }

                // // Loop all variants
                // foreach(ProductOptionsModel variant in variants) {
                foreach(KeyValuePair<string, ProductVariantModel> Entry in product.VariantData) {

                    // Get variant data
                    string mpn = Entry.Value.ManufacturerCode.GetValueOrDefault();
                    string gtin = Entry.Value.Gtin.GetValueOrDefault();
                    decimal unitPrice = Entry.Value.UnitPrice.GetValueOrDefault(0M);
                    decimal weightInGram = Entry.Value.WeightInGram.GetValueOrDefault(0M);
                    decimal stockLevel = Entry.Value.QuantityInStock.GetValueOrDefault(0M);
                    if(product.BundleOfProductsMapping != null) {
                        stockLevel = decimal.MaxValue;
                        foreach(KeyValuePair<ProductItemModel, ProductModel> entry in product.BundleOfProductsMapping) {
                            if(entry.Value.VariantData != null && entry.Value.VariantData.ContainsKey(entry.Value.ProductCode.GetValueOrDefault())) {
                                decimal q = (entry.Value.VariantData[entry.Value.ProductCode.GetValueOrDefault()].QuantityInStock.GetValueOrDefault(0M) / entry.Key.Quantity.GetValueOrDefault(1M));
                                if(q <= 0M) {
                                    stockLevel = 0M;
                                    break;
                                }
                                else if (q < stockLevel) {
                                    stockLevel = q;
                                }
                            }
                            else {
                                stockLevel = 0M;
                                break;
                            }
                        }
                    }
                    string imageUrl = string.IsNullOrEmpty(Entry.Value.Image) ? product.MainImage.GetValueOrDefault() : Entry.Value.Image;
                    // if(product.VariantData != null && product.VariantData.ContainsKey(variant.ProductCode.GetValueOrDefault())) {
                    //     ProductVariantModel model = product.VariantData[variant.ProductCode.GetValueOrDefault()];
                    //     mpn = model.ManufacturerCode.GetValueOrDefault();
                    //     gtin = model.Gtin.GetValueOrDefault();
                    //     unitPrice = model.UnitPrice.GetValueOrDefault(0M);
                    //     weightInGram = model.WeightInGram.GetValueOrDefault(0M);
                    //     imageUrl = model.Image.GetValueOrDefault();
                    //     stockLevel = model.QuantityInStock.GetValueOrDefault(0M);
                    //     imageUrl = string.IsNullOrEmpty(imageUrl) ? product.MainImage.GetValueOrDefault() : imageUrl;     
                    // }

                    // Do not add products that not can be ordered
                    if(stockLevel <= 0M && product.OutOfStockStatus == "Out Of Stock") {
                        continue;
                    }

                    // Get an options string
                    string options = "";
                    string page_name = product.PageName.GetValueOrDefault();
                    if(Entry.Value.Options != null && Entry.Value.Options.Count > 0) {
                        page_name += "?";
                        foreach(KeyValuePair<string, string> Option in Entry.Value.Options) {
                            options += " " + Option.Key + ": " + Option.Value + ",";
                            page_name += System.Net.WebUtility.UrlEncode(Option.Key) + "=" + System.Net.WebUtility.UrlEncode(Option.Value.GetValueOrDefault()) + "%26";
                        }
                        options = options.Trim();
                        options = options.TrimEnd(',');
                        options = " (" + options + ")";
                        page_name = page_name.TrimEnd(new char[] { '%', '2', '6'});
                    }

                    // Add xml
                    xml += "<item>";
                    xml += "<g:id>" + System.Net.WebUtility.HtmlEncode(product.Id.GetValueOrDefault()) + "</g:id>";
                    xml += "<g:title>" + System.Net.WebUtility.HtmlEncode(product.Title.GetValueOrDefault()) + options + "</g:title>";
                    xml += "<g:link>" + base_url + "/produkt/" + page_name + "</g:link>";
                    xml += "<g:canonical_link>" + base_url + "/produkt/" + product.PageName.GetValueOrDefault() + "</g:canonical_link>";
                    xml += "<g:description>" + System.Net.WebUtility.HtmlEncode(product.Body.GetValueOrDefault()) + "</g:description>";
                    xml += "<g:brand>" + System.Net.WebUtility.HtmlEncode(product.Brand.GetValueOrDefault()) + "</g:brand>";
                    xml += "<g:condition>" + product.Condition.GetValueOrDefault("new").ToLower() + "</g:condition>";
                    xml += "<g:model_number>" + Entry.Key.GetValueOrDefault() + "</g:model_number>";
                    xml += "<g:mpn>" + mpn + "</g:mpn>";
                    xml += string.IsNullOrEmpty(imageUrl) ? "<g:image_link>" + base_url + "/img/logo-512.webp</g:image_link>" : "<g:image_link>" + base_url + "/upload/product/" + imageUrl + "</g:image_link>";
                    xml += string.IsNullOrEmpty(gtin) ? "" : "<g:gtin>" + gtin + "</g:gtin><g:identifier_exists>yes</g:identifier_exists>";
                    xml += "<g:price>" + this.CommonService.GetPrice(unitPrice, 1 + (product.ValueAddedTax.GetValueOrDefault() / 100)).ToString("0.##", CultureInfo.InvariantCulture) + " SEK</g:price>";
                    if(product.Discount > 0) {
                        xml += "<g:sale_price>" + this.CommonService.GetPrice(unitPrice,1 + (product.ValueAddedTax.GetValueOrDefault() / 100), 1 - (product.Discount.GetValueOrDefault() / 100)).ToString("0.##", CultureInfo.InvariantCulture) + " SEK</g:sale_price>";
                    }
                    xml += "<g:shipping_weight>" + weightInGram.ToString("0.##", CultureInfo.InvariantCulture) + " g</g:shipping_weight>";
                    xml += "<g:availability>in stock</g:availability>";
                    xml += "<g:product_type>" + System.Net.WebUtility.HtmlEncode(product.GoogleProductType.GetValueOrDefault()) + "</g:product_type>";
                    xml += "<g:shipping>";
                    xml += "<g:country>SE</g:country>";
                    xml += "<g:service>PostNord</g:service>";
                    xml += "<g:price>" + this.CommonService.GetFreight(product.FreightType.GetValueOrDefault(0), weightInGram, 1 + (product.ValueAddedTax.GetValueOrDefault(0M) / 100)).ToString("0.##", CultureInfo.InvariantCulture) + " SEK</g:price>";
                    xml += "</g:shipping>";

                    // Map options to google shopping options
                    if(Entry.Value.Options != null && Entry.Value.Options.Count > 0) {
                        string item_group_id = "";
                        foreach(KeyValuePair<string, string> Option in Entry.Value.Options) {
                            if(Option.Key == "Färg") {
                                item_group_id = "<g:item_group_id>" + product.ProductCode + "</g:item_group_id>";
                                xml += "<g:color>" + Option.Value + "</g:color>";
                            }
                            else if (Option.Key == "Storlek") {
                                item_group_id = "<g:item_group_id>" + product.ProductCode + "</g:item_group_id>";
                                xml += "<g:size>" + Option.Value + "</g:size>";
                            }
                            else if (Option.Key == "Material") {
                                item_group_id = "<g:item_group_id>" + product.ProductCode + "</g:item_group_id>";
                                xml += "<g:material>" + Option.Value + "</g:material>";
                            }
                            else if (Option.Key == "Mönster") {
                                item_group_id = "<g:item_group_id>" + product.ProductCode + "</g:item_group_id>";
                                xml += "<g:pattern>" + Option.Value + "</g:pattern>";
                            }
                            else if (Option.Key == "Kön") {
                                item_group_id = "<g:item_group_id>" + product.ProductCode + "</g:item_group_id>";
                                if(Option.Value == "Man") {
                                    xml += "<g:gender>male</g:gender>";
                                }
                                else if(Option.Value == "Kvinna") {
                                    xml += "<g:gender>female</g:gender>";
                                }
                                else {
                                    xml += "<g:gender>unisex</g:gender>";
                                }
                            }
                            else if (Option.Key == "Åldersgrupp") {
                                item_group_id = "<g:item_group_id>" + product.ProductCode + "</g:item_group_id>";
                                xml += "<g:age_group>" + Option.Value + "</g:age_group>";
                                //Värden som stöds: nyfödd, spädbarn, småbarn, barn, vuxen
                            }
                        }

                        // Add item group id
                        if(item_group_id != "") {
                            xml += item_group_id;
                        }
                    }
                    xml += "</item>";
                }
            }

            // Get more products
            products = await this.ProductService.GetList("Title", "ASC", 100, products.Last()!.GetFilterValue("Title"));
        }

        // End of file
        xml += "</channel>";
        xml += "</rss>";

        // Return the google shopping file
        return File(Encoding.UTF8.GetBytes(xml), "application/xml; charset=utf-8", "produkter.xml", true);

    } // End of the GoogleShopping method

    // Refresh tokens to Fortnox
    // GET: /refresh
    [HttpGet]
    [Route("/refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh() { 
        
        // Get currencies
        Fortnox.CurrenciesRoot? model = await this.FortnoxService.GetCurrencies();
        
        if(model != null && model.Currencies != null) {
            
            // Return currencies as json
            return Ok(model.ToString());
        }
        else {

           return Json(data: new ResponseDataModel(false, "Could not fetch currencies!"));
        }
        
    } // End of the Refresh method

    #endregion

    #region Post methods

    // // Just a test method to add a category
    // [HttpPost]
    // [Route("/post")]
    // [Authorize(Roles = "Administrator, Clown")]
    // public async Task<IActionResult> Post([FromBody]CategoryModel CategoryModel) {

    //     // Add a category
    //     await this.CategoryService.Add(CategoryModel);

    //     // Return a success response
    //     return Ok(JsonSerializer.Serialize<CategoryModel>(CategoryModel));

    // } // End of the Post method

    // // Just a test method to update a category
    // [HttpPut]
    // [Route("/update")]
    // public async Task<IActionResult> Update([FromBody]CategoryModel CategoryModel) {

    //     // Update a category
    //     await this.CategoryService.Update(CategoryModel?.Id!, CategoryModel!);

    //     // Return a success response
    //     return Ok(JsonSerializer.Serialize<CategoryModel>(CategoryModel!));

    // } // End of the Update method

    // // Just a test method to update a category
    // [HttpPut]
    // [Route("/updateincrement/{id}")]
    // public async Task<IActionResult> UpdateIncrement(string id) {

    //     FilterDefinition<CategoryModel> query = Builders<CategoryModel>.Filter.Eq("Id", id);
    //     UpdateDefinition<CategoryModel> update = Builders<CategoryModel>.Update.Inc("PageViews", 1).CurrentDate("DateLastViewed");
        
    //     // Update a category
    //     UpdateResult result = await this.CategoryService.UpdateAtomic(query, update);

    //     // Return a success response
    //     return Ok(JsonSerializer.Serialize<UpdateResult>(result));

    // } // End of the Update method

    // Handle a search request
    // Get, Post: /sok
    [HttpGet, HttpPost]
    [Route("/sok")]
    [AllowAnonymous]
    public async Task<IActionResult> Search(IFormCollection data) {

        // Create parameters
        string kw = "";
        string next = "";

        // Get data from request
        if(data != null && data.Count > 0) {
            kw = data["kw"].ToString();
        }
        else {

            if (ControllerContext.HttpContext.Request.Query.ContainsKey("kw") == true) {
                kw = ControllerContext.HttpContext.Request.Query["kw"].ToString();
            }
            if (ControllerContext.HttpContext.Request.Query.ContainsKey("next") == true) {
                next = ControllerContext.HttpContext.Request.Query["next"].ToString();
            }
        }

        // Get products
        IList<ProductModel>? products = null;
        if(kw != "") {
            products = await this.ProductService.GetBySearch(kw, "Title", "ASC", 20, next);
        }
        else {
            products = await this.ProductService.GetList("Title", "ASC", 20, next);
        }
        if(products is not null) {
            next = products.Count! > 0 ? products.Last()!.GetFilterValue("Title") : "";
        }

        // Get bundled products
        if(products != null && products.Count > 0) {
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
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Sökresultat";
        ViewBag.MetaDescription = "Här visas sökresultatet för din sökfråga. Här visas upp till 20 produkter, du kan möjligtvis hämta fler förslag.";
        ViewBag.MetaKeywords = "sökresultat, produkter";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/sok";
        ViewBag.CurrentPage = "sok";
        ViewBag.Menu = await this.CategoryService.GetMenu();
        ViewBag.Products = products;
        ViewBag.CurrentCulture = new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US"));
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        
        // Return the view
        return View("/Views/Home/Search.cshtml");
        
    } // End of the Search method

    // Contact us
    // POST: /kontakta-oss
    [HttpPost]
    [Route("/kontakta-oss")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ContactUs(IFormCollection collection) {

        // Get recaptcha token
        string token = collection["g-recaptcha-response"].ToString();

        // Verify Recaptcha
        System.Net.IPAddress remoteIpAddress = this.HttpContext!.Connection!.RemoteIpAddress!;
        if(await this.CommonService.VerifyGoogleRecaptcha(token, remoteIpAddress.ToString()) < 0.5M) {
            return Json(data: new ResponseDataModel(false, "Du kunde inte verfieras med recaptcha!"));
        }
        
        // Get the form data
        string from = collection["email"].ToString();
        string subject = collection["subject"].ToString();
        string message = collection["message"].ToString();

        // Transform subject and message
        //subject = System.Web.HttpUtility.HtmlEncode(subject);
        message = System.Web.HttpUtility.HtmlEncode(message);
        message = message.Replace(Environment.NewLine, "<br />");

        // Send an email
        await this.CommonService.SendEmail(this, from, "info@frodling.se", subject, message);

        // Return a success response
        return Json(data: new ResponseDataModel(true, "Tack för att du har kontaktat oss!"));

    } // End of the ContactUs method

    // Return request
    // POST: /retur
    [HttpPost]
    [Route("/retur")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReturnRequest(IFormCollection collection) {

        // Get recaptcha token
        string token = collection["g-recaptcha-response"].ToString();

        // Verify Recaptcha
        System.Net.IPAddress remoteIpAddress = this.HttpContext!.Connection!.RemoteIpAddress!;
        if(await this.CommonService.VerifyGoogleRecaptcha(token, remoteIpAddress.ToString()) < 0.5M) {
            return Json(data: new ResponseDataModel(false, "Du kunde inte verfieras med recaptcha!"));
        }

        // Get form data
        string number = collection["OrderId"].ToString();
        string reason = collection["Reason"].ToString();
        string name = collection["Name"].ToString();
        string from = collection["Email"].ToString();
        string message = collection["Message"].ToString();
        string directory = this.HostingEnvironment.WebRootPath + "/upload/return";

        // Get an order on id
        OrderModel Order = await this.OrderService.GetOneById(number);
        ReturnRequestModel ReturnRequest = await this.ReturnRequestService.GetOneByOrderId(number);

        // Check if the order exists and that a return request has been created before
        if (Order == null || ReturnRequest != null)
        {
            return Json(data: new ResponseDataModel(false, "Detta ordernummer är inte giltigt, om ordern existerar så kan det finnas en returbegäran som redan har skickats till oss."));
        }
        
        // Create a new return request model
        ReturnRequest = new ReturnRequestModel();

        // Update return request
        ReturnRequest.OrderId = number;
        ReturnRequest.IssueDate = DateTime.UtcNow;
        ReturnRequest.Reason = reason;
        ReturnRequest.Name = name;
        ReturnRequest.Email = from;
        ReturnRequest.Message = message;
        ReturnRequest.Status = "Pending";

        // Create image directory if it does not exist
        System.IO.Directory.CreateDirectory(directory);

        // Save files
        foreach (IFormFile file in collection.Files) {
            
            // Make sure that the file has som size
            if (file.Length > 0) {

                // Create a guid
                string filename = Guid.NewGuid().ToString() + ".webp";

                // Make that the list with images not is null
                if (ReturnRequest.Images == null) {
                    ReturnRequest.Images = new List<string>();
                }

                // Save file names
                ReturnRequest.Images.Add(filename);

                // Save the file to disk
                using (var image = Image.Load(file.OpenReadStream())) {

                    //image.Mutate(c => c.Resize(30, 30));
                    var encoder = new SixLabors.ImageSharp.Formats.Webp.WebpEncoder{Quality = 50};
                    image.SaveAsWebp(directory + "/" + filename, encoder);
                }
            }
        }

        // Add a return request
        await this.ReturnRequestService.Add(ReturnRequest);

        // Transform subject and message
        number = System.Web.HttpUtility.HtmlEncode(number);
        name = System.Web.HttpUtility.HtmlEncode(name);
        message = System.Web.HttpUtility.HtmlEncode(message);
        message = message.Replace(Environment.NewLine, "<br />");

        // Create an email body
        string body = "Vi har mottagit en begäran om retur för en order och kommer att behandla denna begäran så skyndsamt som möjligt.<br /><br />"
            + "<b>Ordernummer:</b> " + number + "<br />"
            + "<b>Skäl:</b> " + ReturnRequest.GetReason() + "<br />"
            + "<b>Namn:</b> " + name + "<br />"
            + "<b>E-post:</b> " + from + "<br /><br />"
            + "<b>Meddelande</b><br />"
            + message;

        // Send an emails
        await this.CommonService.SendEmail(this, from, "info@frodling.se", "Returbegäran för order - Frodling.se", body);
        await this.CommonService.SendEmail(this, "info@frodling.se", from, "Returbegäran för order - Frodling.se", body);

        // Return a success response
        return Json(data: new ResponseDataModel(true, "Tack för din begäran om retur."));

    } // End of the ReturnRequest method

    #endregion

    #region Helper methods

    // Create an url post for a sitemap
    private string CreateUrlPost(string url, string priority, string frequency, DateTime lastModifiedDate) {
        
        // Create the string to return
        string xml = "<url>";
        xml += "<loc>" + url + "</loc>";
        xml += "<lastmod>" + string.Format("{0:yyyy-MM-dd}", lastModifiedDate) + "</lastmod>";
        xml += "<changefreq>" + frequency + "</changefreq>";
        xml += "<priority>" + priority + "</priority>";
        xml += "</url>";

        // Return xml
        return xml;

    } // End of the CreateUrlPost method

    #endregion

    #region Validation methods

    // Validate a return request
    // Post: /retur/validera/orderid
    [HttpPost]
    [Route("/retur/validera/orderid")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyReturnRequestOrderId(IFormCollection data) {

        // Get form data
        string id = data["OrderId"].ToString();

        // Get an order on id
        OrderModel Order = await this.OrderService.GetOneById(id);
        ReturnRequestModel ReturnRequest = await this.ReturnRequestService.GetOneByOrderId(id);

        // Check if the order exists and that a return request has been created before
        if (Order == null || ReturnRequest != null)
        {
            return Ok(false);
        }

        // Return a success response
        return Ok(true);

    } // End of the VerifyReturnRequestOrderId method

    #endregion

} // End of the class