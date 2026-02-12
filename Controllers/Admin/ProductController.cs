using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers.Admin;

// Admin Product Controller
[Authorize(AuthenticationSchemes = "Administrator")]
public class ProductController : Controller {

    #region Variables

    private readonly ILogger<ProductController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CommonService CommonService;
    private readonly CategoryService CategoryService;
    private readonly AdministratorService AdministratorService;
    private readonly ProductService ProductService;
    private readonly SupplierService SupplierService;
    private readonly PurchaseOrderService PurchaseOrderService;
    private readonly IWebHostEnvironment HostingEnvironment;
    private readonly string ImageDirectory;

    #endregion

    #region Constructors

    // Creates a new instance
    public ProductController(ILogger<ProductController> logger, IOptionsSnapshot<ShopOptions> shopOptions, CommonService commonService, AdministratorService administratorService, 
        CategoryService categoryService, ProductService productService, SupplierService supplierService, PurchaseOrderService purchaseOrderService, IWebHostEnvironment hostingEnvironment) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.CommonService = commonService;
        this.AdministratorService = administratorService;
        this.CategoryService = categoryService;
        this.ProductService = productService;
        this.SupplierService = supplierService;
        this.PurchaseOrderService = purchaseOrderService;
        this.HostingEnvironment = hostingEnvironment;
        this.ImageDirectory = this.HostingEnvironment.WebRootPath + "/upload/product";
        
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the product list page
    // GET: /admin/produkt
    [HttpGet]
    [Route("/admin/produkt")]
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

        // Get products
        IList<ProductModel>? products = null;
        if(kw != "") {
            products = await this.ProductService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            products = await this.ProductService.GetList(sf, so, pz, next);
        }
        if(products is not null) {
            next = products.Count! > 0 ? products.Last()!.GetFilterValue(sf) : "";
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
        ViewBag.Title = "Produkter";
        ViewBag.MetaDescription = "Här hittar du alla produkter.";
        ViewBag.MetaKeywords = "produkter";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/produkt";
        ViewBag.CurrentPage = "produkt";
        ViewBag.Products = products;
        ViewBag.CurrentCulture = new CultureInfo(this.ShopOptions.GeneralOptions!.BackendCulture.GetValueOrDefault("en-US"));
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/Product/Index.cshtml");

    } // End of the Index method

    // Get the edit page
    // GET: /admin/produkt/redigera/werwer3dsdsdesf
    [Route("/admin/produkt/redigera/{id?}")]
    [HttpGet]
    public async Task<IActionResult> Edit(string id = "") {

        // Get a product by id
        ProductModel Product = await this.ProductService.GetOneById(id);

        // Make sure that the product not is null
        if(Product is null) {
            Product = new ProductModel();
        }

        // Create new variant data if it does not exist
        if(Product.VariantData == null) {
            Product.VariantData = new Dictionary<string, ProductVariantModel>();
        }

        // Get all product variants
        Dictionary<string, ProductVariantModel> ProductVariants = new Dictionary<string, ProductVariantModel>();
        
        // Get variant data permutations
        if(Product.Options != null && Product.Options.Count > 0) {
            
            // Get all product permutations
            Dictionary<string, Dictionary<string, string>> Output = new Dictionary<string, Dictionary<string, string>>();
            this.ProductService.GetVariantDataPermutations(Product.ProductCode.GetValueOrDefault(), new Dictionary<string, string>(), 0, Output, 
                Product.Options.Keys.ToList<string>(), 
                Product.Options.Values.ToList<List<OptionModel>>());

            // Loop product codes
            foreach (KeyValuePair<string, Dictionary<string, string>> Entry in Output) {
                if(Product.VariantData.ContainsKey(Entry.Key)) {

                    // Add an existing variant
                    Product.VariantData[Entry.Key].Options = Entry.Value;
                    ProductVariants.Add(Entry.Key, Product.VariantData[Entry.Key]);
                }
                else {

                    // Add a new variant
                    ProductVariants.Add(Entry.Key, new ProductVariantModel() {
                        Options = Entry.Value
                    });
                }
            }
        }
        else {

            // Add variant data for a product without permutations
            if(Product.VariantData.ContainsKey(Product.ProductCode.GetValueOrDefault())) {

                // Add the existing variant
                ProductVariants.Add(Product.ProductCode.GetValueOrDefault(), Product.VariantData[Product.ProductCode.GetValueOrDefault()]);
            }
            else {

                // Add a new variant
                ProductVariants.Add(Product.ProductCode.GetValueOrDefault(), new ProductVariantModel());
            }
        }

        // Set variant data for the product
        Product.VariantData = ProductVariants;

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Redigera produkt";
        ViewBag.MetaDescription = "Här kan du skapa en ny produkt eller redigera en befintlig.";
        ViewBag.MetaKeywords = "produkt";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/produkt/redigera";
        ViewBag.CurrentPage = "produkt";
        ViewBag.Categories = await this.CategoryService.GetMenu();
        ViewBag.Suppliers = await this.SupplierService.GetList("Name", "ASC", Int32.MaxValue, "");
        ViewBag.Product = Product;
        
        // Return the view
        return View("/Views/Admin/Product/Edit.cshtml");

    } // End of the Edit method

    // Create purchase orders
    // Get: /admin/produkt/inkop
    [HttpGet]
    [Route("/admin/produkt/inkop")]
    public async Task<IActionResult> Purchase() {

        // Create a list with suppliers
        IDictionary<string, List<OrderItemModel>> Suppliers = new Dictionary<string, List<OrderItemModel>>();

        // Get products
        IList<ProductModel> Products = await this.ProductService.GetList("Title", "ASC", 100, "");

        // Loop until no more products can be found
        while(Products.Count > 0) {

            // Loop products
            foreach(ProductModel Product in Products) {

                // Do not purchase inactive products, none stock items and products without variantdata
                if(Product.Inactive.GetValueOrDefault(false) == true || Product.OutOfStockStatus != "Out Of Stock" || Product.VariantData == null) {
                    continue;
                }

                // Do not purchase bundle products
                if(Product.BundleOfProducts != null && Product.BundleOfProducts.Count > 0) {
                    continue;
                }

                // Make sure that the product has a supplier and a order point
                if(Product.SupplierId == null || Product.PurchaseOrderPoint == null) {
                    continue;
                }

                // Loop variants
                foreach(KeyValuePair<string, ProductVariantModel> Entry in Product.VariantData) {

                    // Check if we should make an order
                    if(Entry.Value.QuantityInStock < Product.PurchaseOrderPoint) {

                        // Get an options string
                        // string options = "";
                        // if(Entry.Value.Options != null && Entry.Value.Options.Count > 0) {
                        //     foreach(KeyValuePair<string, string> Option in Entry.Value.Options) {
                        //         options += " " + Option.Key + ": " + Option.Value + ",";
                        //     }
                        //     options = options.Trim();
                        //     options = options.TrimEnd(',');
                        //     options = " (" + options + ")";
                        // }
                        
                        // Create an order item
                        OrderItemModel OrderItem = new OrderItemModel();
                        OrderItem.ProductId = Product.Id.GetValueOrDefault();
                        OrderItem.ProductCode = Entry.Key;
                        OrderItem.ManufacturerCode = Entry.Value.ManufacturerCode.GetValueOrDefault();
                        OrderItem.Gtin = Entry.Value.Gtin.GetValueOrDefault();
                        OrderItem.ProductName = Product.Title.GetValueOrDefault();
                        OrderItem.Options = Entry.Value.Options;
                        OrderItem.UnitPrice = Entry.Value.PurchasePrice.GetValueOrDefault(0M);
                        OrderItem.Quantity = Product.PurchaseQuantity.GetValueOrDefault(0M);
                        OrderItem.UnitCode = Product.UnitCode.GetValueOrDefault("st");
                        
                        // Add order item
                        if(Product.SupplierId != null) {
                            if(Suppliers.ContainsKey(Product.SupplierId)){
                                Suppliers[Product.SupplierId].Add(OrderItem);
                            }
                            else {
                                Suppliers.Add(Product.SupplierId, new List<OrderItemModel>{ OrderItem });
                            }
                            
                        }
                    }
                }
            }

            // Get more products
            Products = await this.ProductService.GetList("Title", "ASC", 100, Products.Last()!.GetFilterValue("Title"));
        }

        // Loop suppliers
        foreach(KeyValuePair<string, List<OrderItemModel>> Entry in Suppliers) {

            // Get a supplier
            SupplierModel? Supplier = await this.SupplierService.GetOneById(Entry.Key);

            // Make sure that a supplier is found
            if(Supplier != null) {

                // Create a purchase order
                PurchaseOrderModel PurchaseOrder = new PurchaseOrderModel();
                PurchaseOrder.IssueDate = DateTime.UtcNow;
                PurchaseOrder.TermsOfPayment = Supplier.TermsOfPayment.GetValueOrDefault();
                PurchaseOrder.SupplierId = Supplier.Id.GetValueOrDefault();
                PurchaseOrder.SupplierPersonId = Supplier.PersonId.GetValueOrDefault();
                PurchaseOrder.SupplierVatType = Supplier.VatType.GetValueOrDefault();
                PurchaseOrder.SupplierVatNumber = Supplier.VatNumber.GetValueOrDefault();
                PurchaseOrder.SupplierContactName = Supplier.ContactName.GetValueOrDefault();
                PurchaseOrder.SupplierPhone = Supplier.PhoneNumber.GetValueOrDefault();
                PurchaseOrder.SupplierEmail = Supplier.Email.GetValueOrDefault();
                PurchaseOrder.OurReference = Supplier.OurReference.GetValueOrDefault();
                PurchaseOrder.OurCustomerNumber = Supplier.OurCustomerNumber.GetValueOrDefault();
                PurchaseOrder.CurrencyCode = Supplier.CurrencyCode.GetValueOrDefault("SEK");
                PurchaseOrder.OrderStatus = "Pending";
                PurchaseOrder.ExportedToErp = false;
                PurchaseOrder.Comment = "";
                PurchaseOrder.InvoiceAddress = Supplier.InvoiceAddress;
                PurchaseOrder.DeliveryAddress = new AddressModel {
                    Name = "A Name Not Yet Taken AB",
                    Line1 = "Gråsejsvägen 6",
                    PostCode = "30264",
                    City = "Halmstad",
                    CountryCode = "SE"
                };
                PurchaseOrder.OrderItems = Entry.Value;
                
                // Add a purchase order
                await this.PurchaseOrderService.Add(PurchaseOrder);
            }
        }

        // Redirect to purchase orders
        return Redirect("/admin/inkopsorder");
        //return Json(data: new ResponseDataModel(true, $"Inköpsordrar har skapats för produkter som har färre enheter i lagret än beställningspunkten!")); 

    } // End of the Purchase method

    #endregion

    #region Post methods

    // Get products by keywords
    // Post: /admin/produkt
    [HttpPost]
    [Route("/admin/produkt")]
    public async Task<IActionResult> Search(IFormCollection data) {

        // Get parameters
        string kw = data["kw"].ToString();
        Int32 pz = Convert.ToInt32(data["pz"]);
        string sf = data["sf"].ToString();
        string so = data["so"].ToString();
        string next = "";

        // Get products
        IList<ProductModel>? products = null;
        if(kw != "") {
            products = await this.ProductService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            products = await this.ProductService.GetList(sf, so, pz, next);
        }
        if(products is not null) {
            next = products.Count! > 0 ? products.Last()!.GetFilterValue(sf) : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Produkter";
        ViewBag.MetaDescription = "Här hittar du alla produkter.";
        ViewBag.MetaKeywords = "produkter";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/produkt";
        ViewBag.CurrentPage = "produkt";
        ViewBag.Products = products;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/Product/Index.cshtml");
        
    } // End of the Search method

    // Add or update a product
    // Post: /admin/produkt/redigera
    [HttpPost]
    [Route("/admin/produkt/redigera")]
    public async Task<IActionResult> Edit(IFormCollection data) {

        // Get a product by id
        ProductModel product = await this.ProductService.GetOneById(data["Id"].ToString());

        // Make sure that the product not is null
        if(product is null) {

            // Create a new product
            product = new ProductModel();
            product.DateAdded = DateTime.UtcNow;
            product.DateLastViewed = DateTime.UtcNow;
            product.PageViews = 0;
            product.Buys = 0;
            product.Rating = 0.00M;
            product.AdditionalImages = new List<string>();         
        }

        // Update product
        product.ProductCode = data["ProductCode"].ToString();
        //product.ManufacturerCode = data["ManufacturerCode"].ToString();
        //product.UnitPrice = this.CommonService.ParseValidDecimal(data["UnitPrice"].ToString().Replace(",", "."), 0.000M);
        product.UnitCode = data["UnitCode"].ToString();
        product.Condition = data["Condition"].ToString();
        product.Discount = this.CommonService.ParseValidDecimal(data["Discount"].ToString().Replace(",", "."), 0.000M);
        product.ValueAddedTax = this.CommonService.ParseValidDecimal(data["ValueAddedTax"].ToString().Replace(",", "."), 0.000M);
        product.Brand = data["Brand"].ToString();
        product.Title = data["Title"].ToString();
        product.Body = data["Body"].ToString();
        product.MetaDescription = data["MetaDescription"].ToString();
        product.MetaKeywords = data["MetaKeywords"].ToString();
        product.PageName = data["PageName"].ToString();
        product.GoogleProductType = data["GoogleProductType"].ToString();
        product.Featured = Convert.ToBoolean(data["Featured"]);
        product.NotGoogleShopping = Convert.ToBoolean(data["NotGoogleShopping"]);
        product.Inactive = Convert.ToBoolean(data["Inactive"]);
        product.AffiliateLink = data["AffiliateLink"].ToString();
        product.OutOfStockStatus = data["OutOfStockStatus"].ToString();
        product.PurchaseOrderPoint = this.CommonService.ParseValidDecimal(data["PurchaseOrderPoint"].ToString().Replace(",", "."), 0.000M);
        product.PurchaseQuantity = this.CommonService.ParseValidDecimal(data["PurchaseQuantity"].ToString().Replace(",", "."), 0.000M);
        product.FreightType = Convert.ToInt32(data["FreightType"].ToString());
        product.Location = data["Location"].ToString();
        product.SupplierId = data["SupplierId"].ToString();
        product.CategoryId = data["CategoryId"].ToList<string>();
        product.DateUpdated = DateTime.UtcNow;

        // Add bundle products
        string?[] bundle_product_id = data["BundleItemProductId"].ToArray();
        string?[] bundle_quantity = data["BundleItemQuantity"].ToArray();
        Int32 bundle_count = bundle_product_id != null ? bundle_product_id.Length : 0;
        product.BundleOfProducts = new List<ProductItemModel>();
        for(int i = 0; i < bundle_count; i++) {
            
            // Make sure that a product id exists
            if(bundle_product_id![i] != "") {

                // Get a product
                ProductModel p = await this.ProductService.GetOneById(bundle_product_id![i].GetValueOrDefault());

                // Check if the product has variants
                if(p.VariantData != null && p.VariantData.Count > 1) {
                    
                    // Return an error response
                    return Json(data: new ResponseDataModel(false, $"Du kan inte lägga till {p.ProductCode} i ett paket, detta eftersom denna produkt har alternativ (varianter)."));
                }
                
                // Add a product to the bundle
                ProductItemModel item = new ProductItemModel{
                    ProductId = p.Id,
                    ProductCode = p.ProductCode,
                    ProductName = p.Title,
                    Quantity = this.CommonService.ParseValidDecimal(bundle_quantity[i].GetValueOrDefault(), 1),
                    UnitPrice =  p.GetPrice()
                };
                product.BundleOfProducts.Add(item);
            }
        }

        // Add accessories
        string?[] accessory_product_id = data["AccessoryItemProductId"].ToArray();
        Int32 accessory_count = accessory_product_id != null ? accessory_product_id.Length : 0;
        product.AccessoryProducts = new List<ProductItemModel>();
        for(int i = 0; i < accessory_count; i++) {
            
            // Make sure that a product id exists
            if(accessory_product_id![i] != "") {

                // Get a product
                ProductModel p = await this.ProductService.GetOneById(accessory_product_id![i].GetValueOrDefault());

                ProductItemModel item = new ProductItemModel{
                    ProductId = p.Id,
                    ProductCode = p.ProductCode,
                    ProductName = p.Title,
                    Quantity = 1,
                    UnitPrice = p.GetPrice()
                };
                product.AccessoryProducts.Add(item);
            }
        }

        // Add options
        string?[] option_group_name = data["OptionGroupName"].ToArray();
        string?[] option_title = data["OptionTitle"].ToArray();
        string?[] option_product_code_suffix = data["OptionProductCodeSuffix"].ToArray();
        // string[] option_mpn_suffix = data["OptionMpnSuffix"].ToArray();
        // string[] option_weight_in_gram_addition = data["OptionWeightInGramAddition"].ToArray();
        // string[] option_price_addition = data["OptionPriceAddition"].ToArray();
        Int32 option_count = option_group_name != null ? option_group_name.Length : 0;
        product.Options = new Dictionary<string, List<OptionModel>>();
        string? group_name = option_group_name != null && option_group_name.Length > 0 ? option_group_name[0] : "";
        List<OptionModel> list = new List<OptionModel>();

        // Make sure that this product not is a bundle product
        if(option_count > 0 && product.BundleOfProducts != null && product.BundleOfProducts.Count > 0) {
            
            // Return an error response
            return Json(data: new ResponseDataModel(false, $"En paketprodukt kan inte ha alternativ (varianter), ta bort alla ingående produkter i paketet eller ta bort alla alternativ (varianter)!"));
        }

        // Loop options
        for(int i = 0; i < option_count; i++) {

            // Change group name
            if(option_group_name![i] != group_name) {
                product.Options.Add(group_name.GetValueOrDefault(), list);
                list = new List<OptionModel>();
                group_name = option_group_name[i];
            }

            // Add option
            if (option_title[i] != "") {
                list.Add(new OptionModel {
                    Title = option_title[i],
                    ProductCodeSuffix = option_product_code_suffix[i],
                    //MpnSuffix = option_mpn_suffix[i],
                    //WeightInGramAddition = this.CommonService.ParseValidDecimal(option_weight_in_gram_addition[i].ToString().Replace(",", ".")),
                    //PriceAddition = this.CommonService.ParseValidDecimal(option_price_addition[i].ToString().Replace(",", "."))
                });
            }
        }
        if(list.Count > 0) {
            product.Options.Add(group_name.GetValueOrDefault(), list);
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

            if(product.MainImage == images_to_delete![i]) {
                product.MainImage = null;
            }
            else if (product.AdditionalImages != null) {
                product.AdditionalImages.Remove(images_to_delete![i].GetValueOrDefault());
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
                    product.MainImage = filename;
                }
                else {
                    product.AdditionalImages!.Add(filename);
                }

                // Save the file to disk
                using (var image = Image.Load(file.OpenReadStream())) {

                    //image.Mutate(c => c.Resize(30, 30));
                    var encoder = new SixLabors.ImageSharp.Formats.Webp.WebpEncoder{Quality = 50};
                    image.SaveAsWebp(this.ImageDirectory + "/" + filename, encoder);
                }
            }
        }

        // Save variants
        string?[] variantProductCode = data["VariantProductCode"].ToArray();
        string?[] variantOptions = data["VariantOptions"].ToArray();
        string?[] variantManufacturerCode = data["VariantManufacturerCode"].ToArray();
        string?[] variantGtin = data["VariantGtin"].ToArray();
        string?[] variantUnitPrice = data["VariantUnitPrice"].ToArray();
        string?[] variantPurchasePrice = data["VariantPurchasePrice"].ToArray();
        string?[] variantWeightInGram = data["VariantWeightInGram"].ToArray();
        string?[] variantQuantityInStock = data["VariantQuantityInStock"].ToArray();
        string?[] variantImage = data["VariantImage"].ToArray();
        Int32 variantCount = variantProductCode != null ? variantProductCode.Length : 0;
        product.VariantData = new Dictionary<string, ProductVariantModel>();
        for(int i = 0; i < variantCount; i++) {
            
            // Make sure that a product code exists
            if(variantProductCode![i] != "") {

                // Create a new stock data model
                ProductVariantModel item = new ProductVariantModel {
                    ManufacturerCode = variantManufacturerCode[i],
                    Gtin = variantGtin[i],
                    UnitPrice = this.CommonService.ParseValidDecimal(variantUnitPrice[i].GetValueOrDefault().Replace(",", "."), 0.000M),
                    PurchasePrice = this.CommonService.ParseValidDecimal(variantPurchasePrice[i].GetValueOrDefault().Replace(",", "."), 0.000M),
                    WeightInGram = this.CommonService.ParseValidDecimal(variantWeightInGram[i].GetValueOrDefault().Replace(",", "."), 0.000M),
                    QuantityInStock = this.CommonService.ParseValidDecimal(variantQuantityInStock[i].GetValueOrDefault().Replace(",", "."), 0.000M),
                    Image = variantImage[i].GetValueOrDefault().Contains(".") ? variantImage[i] : "",
                    Options = JsonSerializer.Deserialize<Dictionary<string, string>>(variantOptions[i].GetValueOrDefault())
                };
                product.VariantData.Add(variantProductCode![i].GetValueOrDefault(), item);
            }
        }

        // Save the product (Add or Update)
        if(product.Id == null) {
            await this.ProductService.Add(product);
        }
        else {
            await this.ProductService.Update(product.Id.GetValueOrDefault(), product);
        }
        
        // Return success
        return Json(data: new ResponseDataModel(true, $"Produkten har uppdaterats!", "/admin/produkt/redigera/" + product.Id.GetValueOrDefault())); 
        // // Return the view
        // eturn Redirect("/admin/produkt");

    } // End of the Edit method

    // Delete a product
    // Post: /admin/produkt/radera
    [HttpPost, HttpDelete]
    [Route("/admin/produkt/radera")]
    public async Task<IActionResult> Delete(IFormCollection data) {

        // Get form data
        string?[] items = data["select"].ToArray();

        // Get count
        Int32 count = items != null ? items.Length : 0;

        // Loop items to delete
        for(int i = 0; i < count; i++) {

            // Get a product by id
            ProductModel product = await this.ProductService.GetOneById(items![i].GetValueOrDefault());

            // Make sure that product not is null
            if(product != null) {

                // Delete main image
                if(System.IO.File.Exists(this.ImageDirectory + "/" + product.MainImage!)) {
                    System.IO.File.Delete(this.ImageDirectory + "/" + product.MainImage!);
                }

                // Delete additional images
                if(product.AdditionalImages != null) {
                    foreach(string name in product.AdditionalImages) {
                        if(System.IO.File.Exists(this.ImageDirectory + "/" + name)) {
                            System.IO.File.Delete(this.ImageDirectory + "/" + name);
                        }
                    }
                }
                
                // Delete a product
                await this.ProductService.Delete(product.Id!.ToString());
            }
        }
        
        // Return the view
        return Json(data: new ResponseDataModel(true, $"Markerade produkter har tagits bort!")); 

    } // End of the delete method

    #endregion

    #region Validation

    // Validate a page name
    // Post: /admin/produkt/validera/sidnamn
    [HttpPost]
    [Route("/admin/produkt/validera/sidnamn")]
    public async Task<IActionResult> VerifyPageName(IFormCollection data) {

        // Get form data
        string id = data["id"].ToString();
        string name = data["PageName"].ToString();

        // Get a product on page name
        ProductModel product = await this.ProductService.GetOneByPageName(name);

        // Check if the page name exists already
        if (product != null && id != product.Id) {
            
            return Ok(false);
        }

        // Return a success response
        return Ok(true);

    } // End of the VerifyPageName method

    #endregion

    #region Ajax methods

    // Get a partial view with product details
    // GET: /admin/produkt/select/klasdjflksajdflk
    [HttpGet]
    [Route("/admin/produkt/select/{kw?}")]
    public async Task<IActionResult> GetProductSelectOptions(string kw = "") {
        
        // Get products
        ViewBag.Products = await this.ProductService.GetBySearch(kw, "Title", "ASC", 20, "");

        // Return the partial view
        return PartialView("/Views/Admin/Shared/_ProductSelect.cshtml");

    } // End of the GetProductSelectOptions method

    #endregion

} // End of the class