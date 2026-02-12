using MongoDB.Driver;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Helpers;
using Annytab.Frodling.Options;
using QRCoder;

namespace Annytab.Frodling.Controllers;

// Checkout Controller
[Authorize(AuthenticationSchemes = "Customer")]
public class CheckoutController : BaseController {

    #region Variables

    private readonly ILogger<CheckoutController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CustomerService CustomerService;
    private readonly CategoryService CategoryService;
    private readonly ProductService ProductService;
    private readonly OrderService OrderService;
    private readonly PayPalService PayPalService;
    private readonly CommonService CommonService;
    private readonly FortnoxService FortnoxService;

    #endregion

    #region Constructors

    // Creates a new instance
    public CheckoutController(IRazorViewEngine view_engine, ILogger<CheckoutController> logger, IOptionsSnapshot<ShopOptions> shopOptions, 
        CustomerService customerService, CategoryService categoryService, ProductService productService, 
        OrderService orderService, PayPalService payPalService, CommonService commonService, FortnoxService fortnoxService) : base(view_engine) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.CustomerService = customerService;
        this.CategoryService = categoryService;
        this.ProductService = productService;
        this.OrderService = orderService;
        this.PayPalService = payPalService;
        this.CommonService = commonService;
        this.FortnoxService = fortnoxService;

    } // End of the constructor

    #endregion

    #region Get methods

    // TEST UPDATE STOCK LEVELS
    // GET: /kassa/lageruppdatering
    // [Route("/kassa/lageruppdatering")]
    // [AllowAnonymous]
    // public async Task<IActionResult> UpdateStockLevels() {

    //     // Get the shopping cart
    //     Dictionary<string, OrderItemModel>? ShoppingCart = HttpContext.Session.Get<Dictionary<string, OrderItemModel>>("ShoppingCart");

    //     // Make sure that the shopping cart not is null
    //     if(ShoppingCart != null) {
  
    //         List<OrderItemModel> items = ShoppingCart.Values.ToList<OrderItemModel>();

    //         UpdateResult? result = await this.ProductService.UpdateStockQuantity(items);
    //     }
        
    //     // Redirect to checkout
    //     return Redirect("/kassa");

    // } // End of the Index method

    // Get the index page
    // GET: /kassa
    [Route("/kassa")]
    [AllowAnonymous]
    public async Task<IActionResult> Index() {

        // Get signed in customer
        Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Customer")!;
        CustomerModel? customer = claim != null ? JsonSerializer.Deserialize<CustomerModel>(claim.Value) : null;

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Kassa";
        ViewBag.MetaDescription = "Här kan du redigera din varukorg och skicka in din beställning till oss.";
        ViewBag.MetaKeywords = "kassa, betala, checka ut";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kassa";
        ViewBag.CurrentPage = "kassa";
        ViewBag.Menu = await this.CategoryService.GetMenu();

        // Get the shopping cart
        Dictionary<string, OrderItemModel>? shoppingCart = HttpContext.Session.Get<Dictionary<string, OrderItemModel>>("ShoppingCart");

        // Calculate totals
        OrderTotalModel cartTotals = new OrderTotalModel();
        if(shoppingCart != null) {

           cartTotals = this.CommonService.GetOrderTotals(shoppingCart.Values.ToList<OrderItemModel>());
        }

        // Add data to the checkout view
        ViewBag.ShoppingCart = HttpContext.Session.Get<Dictionary<string, OrderItemModel>>("ShoppingCart");
        ViewBag.Customer = customer;
        ViewBag.CartTotals = cartTotals;
        ViewBag.StockStatus = HttpContext.Session.Get<Dictionary<string, string>>("StockStatus");
        ViewBag.CurrentCulture = new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US"));

        // Return the view
        return View();

    } // End of the Index method

    // Get a payment page
    // GET: /kassa/betalning/{id?}
    [Route("/kassa/betalning/{id?}")]
    [AllowAnonymous]
    public async Task<IActionResult> Payment(string id = "") {

        // Get secret
        string RequestSecret = "";
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("secret") == true) {

            RequestSecret = ControllerContext.HttpContext.Request.Query["secret"].ToString();
        }

        // Get an order
        OrderModel order = await this.OrderService.GetOneById(id);

        // Make sure that the order not is null
        if(order == null) {
            return NotFound();
        }

        // Create swish qr-code
        byte[] qrCodeAsPngByteArr = new byte[0];
        string swish = "C1235370366;" + order.Total.GetValueOrDefault(0M).ToString(new CultureInfo("sv-SE")) + ";FR-" + order.Id.GetValueOrDefault() + ";6";
        using (QRCodeGenerator qrGenerator = new QRCodeGenerator()) {
            using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(swish, QRCodeGenerator.ECCLevel.Q)){
                using(PngByteQRCode qrCode = new PngByteQRCode(qrCodeData)) {
                    qrCodeAsPngByteArr = qrCode.GetGraphic(20);
                }
            }
        }

        // Create an invoice
        ViewDataDictionary viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
        viewData.Add("DocumentType", "Invoice");
        viewData.Add("CurrentCulture", new CultureInfo("sv-SE"));
        viewData.Add("Order", order);

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Betala för din order";
        ViewBag.MetaDescription = "Här kan du betala för din order.";
        ViewBag.MetaKeywords = "Betala för din order";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kassa/betalning";
        ViewBag.CurrentPage = "kassa";
        ViewBag.Menu = await this.CategoryService.GetMenu();
        ViewBag.Order = order;
        ViewBag.QRCode = "data:image/png;base64," + Convert.ToBase64String(qrCodeAsPngByteArr);
        ViewBag.Html = await this.RenderViewToString("/Views/Shared/_Order.cshtml", viewData);
        
        // Return the view
        return View("/Views/Checkout/Payment.cshtml");

    } // End of the Payment method

    // Get an order confirmation page
    // GET: /kassa/orderbekraftelse/aksdfljsdlkfj
    [Route("/kassa/orderbekraftelse/{id?}")]
    [AllowAnonymous]
    public async Task<IActionResult> OrderConfirmation(string id = "") {

        // // Get secret
        // string RequestSecret = "";
        // if (ControllerContext.HttpContext.Request.Query.ContainsKey("secret") == true) {

        //     RequestSecret = ControllerContext.HttpContext.Request.Query["secret"].ToString();
        // }

        // // Get secret from session
        // string? OrderSecret = HttpContext.Session.Get<string>("OrderSecret");

        // // Make sure that the request secret equals the order secret
        // if(OrderSecret != RequestSecret) {
        //     return Unauthorized();
        // }

        // Get the order
        OrderModel Order = await this.OrderService.GetOneById(id);
        CultureInfo CurrentCulture = new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US"));

        // Make sure that the order not is null
        if(Order == null) {
            return NotFound();
        }

        // Create an order confirmation
        ViewDataDictionary viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
        viewData.Add("DocumentType", "Order");
        viewData.Add("CurrentCulture", CurrentCulture);
        viewData.Add("Order", Order);

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Orderbekräftelse";
        ViewBag.MetaDescription = "Tack så mycket för din beställning och välkommen åter.";
        ViewBag.MetaKeywords = "orderbekräftelse";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/kassa/orderbekraftelse";
        ViewBag.CurrentPage = "kassa";
        ViewBag.Menu = await this.CategoryService.GetMenu();
        ViewBag.Order = Order;
        ViewBag.Html = await this.RenderViewToString("/Views/Shared/_Order.cshtml", viewData);

        // Remove order secret session
        HttpContext.Session.Remove("OrderSecret");

        // Return the view
        return View();

    } // End of the OrderConfirmation method

    // Create a paypal order
    // GET: /kassa/paypal/order/{id?}
    [Route("/kassa/paypal/order/{id?}")]
    [AllowAnonymous]
    public async Task<IActionResult> PayPalCreateOrder(string id = "") {

        // Get an order
        OrderModel order = await this.OrderService.GetOneById(id);

        // Make sure that the order not is null
        if(order == null) {
            return NotFound();
        }

        // Create a paypal order
        string json = await this.PayPalService.CreateOrder(order);

        // Return a success response
        return Content(json, "application/json");

    } // End of the PayPalCreateOrder method

    // Capture a paypal order
    // GET: /kassa/paypal/order/{id?}
    [Route("/kassa/paypal/betala/{id?}")]
    [AllowAnonymous]
    public async Task<IActionResult> PayPalCaptureOrder(string id = "") {

        // Capture a paypal order
        string json = await this.PayPalService.CaptureOrder(id);

        // Return a success response
        return Content(json, "application/json");

    } // End of the PayPalCaptureOrder method

    #endregion

    #region Post methods

    // Add to cart
    // Post: /varukorg/lagg-till
    [HttpPost]
    [Route("/varukorg/lagg-till")]
    [AllowAnonymous]
    public async Task<IActionResult> AddToCart(IFormCollection data) {

        // Get the shopping cart from a session
        Dictionary<string, OrderItemModel>? shoppingCart = HttpContext.Session.Get<Dictionary<string, OrderItemModel>>("ShoppingCart");

        // Get the product
        ProductModel product = await this.ProductService.GetOneById(data["ProductId"].ToString());

        // Make sure that a product is found
        if(product == null) {
            return NotFound();
        }

        // Create a new order item model
        OrderItemModel item = new OrderItemModel();
        item.ProductId = data["ProductId"].ToString();
        item.ProductCode = data["ProductCode"].ToString();
        item.ManufacturerCode = data["ManufacturerCode"].ToString();
        item.Gtin = string.IsNullOrEmpty(data["ProductGtin"].ToString()) ? null : data["ProductGtin"].ToString();
        item.ProductName = data["ProductName"].ToString();
        item.PageName = product.PageName;
        item.VariantImage = data["VariantImage"].ToString();
        if(product.Options != null && product.Options.Count > 0) {
            item.Options = new Dictionary<string, string>();
            item.PageName += "?";
            foreach(KeyValuePair<string, List<OptionModel>> entry in product.Options) {
                item.Options.Add(entry.Key, data[entry.Key].ToString());
                item.PageName += System.Web.HttpUtility.UrlEncode(entry.Key) + "=" + System.Web.HttpUtility.UrlEncode(data[entry.Key].ToString()) + "&";
            }
            item.PageName = item.PageName.TrimEnd('&');
        }
        item.WeightInGram = this.CommonService.ParseValidDecimal(data["ProductWeight"].ToString());
        item.Quantity = this.CommonService.ParseValidDecimal(data["Quantity"].ToString());
        item.UnitCode = product.UnitCode;
        item.VatRate = Math.Round(product.ValueAddedTax.GetValueOrDefault() / 100, 2, MidpointRounding.AwayFromZero);
        item.UnitPrice = Math.Round(this.CommonService.ParseValidDecimal(data["ProductPrice"].ToString()) / (1 + item.VatRate.GetValueOrDefault(0M)), 2, MidpointRounding.AwayFromZero);
        item.OrdinaryPrice = Math.Round(this.CommonService.ParseValidDecimal(data["OrdinaryPrice"].ToString()) / (1 + item.VatRate.GetValueOrDefault(0M)), 2, MidpointRounding.AwayFromZero);
        item.FreightType = product.FreightType;
        item.SubRows = new List<OrderItemModel>();

        // Add subrows
        if(product.BundleOfProducts != null) {
            
            // Loop bundle of products
            foreach(ProductItemModel bundle in product.BundleOfProducts) {

                // Get the product
                ProductModel sub_product = await this.ProductService.GetOneById(bundle.ProductId.GetValueOrDefault());

                // Get data
                string? gtin = null;
                string? mpn = null;
                decimal? weightInGram = null;
                decimal? unitPrice = null;
                if(sub_product.VariantData != null && sub_product.VariantData.ContainsKey(sub_product.ProductCode.GetValueOrDefault())) {
                    ProductVariantModel variant = sub_product.VariantData[sub_product.ProductCode.GetValueOrDefault()];
                    mpn = variant.ManufacturerCode.GetValueOrDefault();
                    gtin = variant.Gtin.GetValueOrDefault();
                    weightInGram = variant.WeightInGram;
                    unitPrice = variant.UnitPrice;
                }

                // Add a sub row
                item.SubRows.Add(new OrderItemModel {
                    ProductId = sub_product.Id,
                    ProductCode = sub_product.ProductCode,
                    ManufacturerCode = mpn,
                    Gtin = gtin,
                    ProductName = sub_product.Title,
                    PageName = sub_product.PageName,
                    VariantImage = sub_product.MainImage,
                    Options = null,
                    WeightInGram = weightInGram,
                    Quantity = bundle.Quantity,
                    UnitCode = sub_product.UnitCode,
                    VatRate = Math.Round(sub_product.ValueAddedTax.GetValueOrDefault() / 100, 2, MidpointRounding.AwayFromZero),
                    UnitPrice = Math.Round(unitPrice.GetValueOrDefault() * (1 - (sub_product.Discount.GetValueOrDefault() / 100)), 2, MidpointRounding.AwayFromZero),
                    OrdinaryPrice = unitPrice.GetValueOrDefault(),
                    FreightType = sub_product.FreightType
                });
            }
        }
        
        // Make sure that the shopping cart not is null
        if (shoppingCart != null) {
            
            // Check if the product code exists in the shopping cart
            if (shoppingCart.ContainsKey(item.ProductCode)) {
                
                // Get the cart item
                OrderItemModel itemInCart = shoppingCart[item.ProductCode];

                // Adjust the quantity
                itemInCart.Quantity += item.Quantity;
            }
            else {

                // Add the cart item to the shopping cart
                shoppingCart.Add(item.ProductCode, item);
            }
        }
        else {
            
            // Create a new dictionary
            shoppingCart = new Dictionary<string, OrderItemModel>(10);

            // Add the cart item to the shopping cart
            shoppingCart.Add(item.ProductCode, item);
        }

        // Update shopping cart session
        HttpContext.Session.Set<Dictionary<string, OrderItemModel>>("ShoppingCart", shoppingCart);

        // Update cart quantity
        decimal cartQuantity = 0;
        foreach(KeyValuePair<string, OrderItemModel> entry in shoppingCart) {
          cartQuantity += entry.Value.Quantity.GetValueOrDefault(0M);
        }
        HttpContext.Session.Set<decimal>("CartQuantity", cartQuantity);

        // Update stock status
        Dictionary<string, string>? stockStatus = HttpContext.Session.Get<Dictionary<string, string>>("StockStatus");
        if(stockStatus != null) {
            if(stockStatus.ContainsKey(item.ProductCode)) {
                stockStatus[item.ProductCode] = data["ProductStockStatus"].ToString();
            }
            else {
                stockStatus.Add(item.ProductCode, data["ProductStockStatus"].ToString());
            }
        }
        else {
            stockStatus = new Dictionary<string, string>();
            stockStatus.Add(item.ProductCode, data["ProductStockStatus"].ToString());
        }
        HttpContext.Session.Set<Dictionary<string, string>>("StockStatus", stockStatus);

        // Return a shopping cart
        return Json(data: shoppingCart);

    } // End of the AddToCart method

    // Update a cart
    // Post: /varukorg/uppdatera
    [HttpPost]
    [Route("/varukorg/uppdatera")]
    [AllowAnonymous]
    public IActionResult UpdateCart(IFormCollection data) {

        // Get the shopping cart from a session
        Dictionary<string, OrderItemModel>? shoppingCart = HttpContext.Session.Get<Dictionary<string, OrderItemModel>>("ShoppingCart");

        // Get form data
        string productCode = data["ProductCode"].ToString();
        decimal quantity = this.CommonService.ParseValidDecimal(data["Quantity"].ToString());

        // Make sure that there is a shopping cart
        if(shoppingCart == null){
            return Json(data: new ResponseDataModel(false, "Varukorgen är tom!"));
        }
        else if(!shoppingCart.ContainsKey(productCode)) {
            return Json(data: new ResponseDataModel(false, $"{productCode} finns ej i varukorgen!"));
        }

        // Check the quantity
        if(quantity == 0) {

            // Remove the item
            shoppingCart.Remove(productCode);
        }
        else {

            // Get the item in cart
            OrderItemModel itemInCart = shoppingCart[productCode];

            // Adjust the quantity
            itemInCart.Quantity = quantity;
        }

        // Update the session
        HttpContext.Session.Set<Dictionary<string, OrderItemModel>>("ShoppingCart", shoppingCart);

        // Update cart quantity
        decimal cartQuantity = 0;
        foreach(KeyValuePair<string, OrderItemModel> entry in shoppingCart) {
          cartQuantity += entry.Value.Quantity.GetValueOrDefault(0M);
        }
        HttpContext.Session.Set<decimal>("CartQuantity", cartQuantity);
        
        // Return a success response
        return Json(data: new ResponseDataModel(true, "Varukorgen har uppdaterats!", "/kassa"));

    } // End of the UpdateCart method

    // Logga in
    // POST: /kassa/inloggning
    [HttpPost]
    [Route("/kassa/inloggning")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Login(IFormCollection collection) {
        
        // Get the form data
        string email = collection["email"].ToString();
        string password = collection["password"].ToString();

        // Get a customer
        CustomerModel user = await this.CustomerService.GetOneByEmail(email);

        // Check if the email exists and if the password is correct
        if (user != null && await this.CustomerService.ValidatePassword(user, password))
        {
            // Create claims
            ClaimsIdentity identity = new ClaimsIdentity("Customer");
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id.GetValueOrDefault()));
            identity.AddClaim(new Claim("Customer", JsonSerializer.Serialize<CustomerModel>(user)));
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            // Sign in the customer
            await HttpContext.SignInAsync("Customer", principal);

            // Return success
            return Json(data: new ResponseDataModel(true, "", "/kassa")); 
        }
        else {

            // Return failure
            return Json(data: new ResponseDataModel(false, $"Användarnamnet eller lösenordet är felaktigt!"));
        }

    } // End of the Login method

    // Create an order
    // Post: /kassa/order
    [HttpPost]
    [Route("/kassa/order")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> CreateOrder(IFormCollection data) {

        // Get the shopping cart from a session
        Dictionary<string, OrderItemModel>? ShoppingCart = HttpContext.Session.Get<Dictionary<string, OrderItemModel>>("ShoppingCart");

        // Make sure that the shopping cart not is null
        if(ShoppingCart == null) {
            
            // Return an error response
            return Json(data: new ResponseDataModel(false, "Din varukorg är tom!"));
        }

        // Get signed in customer
        Claim claim = this.ControllerContext!.HttpContext!.User!.FindFirst("Customer")!;
        CustomerModel? customer = claim != null ? JsonSerializer.Deserialize<CustomerModel>(claim.Value) : null;

        // Add the order
        OrderModel order = new OrderModel();
        order.IssueDate = DateTime.UtcNow;
        order.Paid = false;
        order.DocumentType = "Order";
        //order.PaymentReference = "FR-" + Convert.ToString((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds);
        order.OfferExpiresDate = null;
        order.TermsOfDelivery =  "DAT";
        order.TermsOfPayment =  "10";
        order.ModeOfDelivery =  "PostNord";
        order.PaymentMethod = "PayPal";
        order.CustomerId = customer != null ? customer.Id.GetValueOrDefault() : null;
        order.CustomerPersonId = (String.IsNullOrEmpty(data["CustomerPersonId"]) ? null : data["CustomerPersonId"].ToString());
        order.CustomerVatNumber = (String.IsNullOrEmpty(data["CustomerVatNumber"]) ? null : data["CustomerVatNumber"].ToString());
        order.CurrencyCode = "SEK";
        order.CustomerType = data["CustomerType"].ToString();
        order.CustomerName = data["CustomerName"].ToString();
        order.CustomerPhone = data["CustomerPhone"].ToString();
        order.CustomerEmail = data["CustomerEmail"].ToString();
        order.DeliveryAddress = new AddressModel {
            Name = data["DeliveryAddressName"].ToString(),
            Line1 = data["DeliveryAddressLine1"].ToString(),
            Line2 = data["DeliveryAddressLine2"].ToString(),
            PostCode = data["DeliveryAddressPostCode"].ToString(),
            City = data["DeliveryAddressCity"].ToString(),
            CountryCode = data["DeliveryAddressCountryCode"].ToString()
        };
        bool deviating_invoice_address = Convert.ToBoolean(data["DeviatingInvoiceAddress"]);
        if(deviating_invoice_address == true) {
            order.InvoiceAddress = new AddressModel {
                Name = data["InvoiceAddressName"].ToString() != "" ? data["InvoiceAddressName"].ToString() : data["DeliveryAddressName"].ToString(),
                Line1 = data["InvoiceAddressLine1"].ToString() != "" ? data["InvoiceAddressLine1"].ToString() : data["DeliveryAddressLine1"].ToString(),
                Line2 = data["InvoiceAddressLine2"].ToString(),
                PostCode = data["InvoiceAddressPostCode"].ToString() != "" ? data["InvoiceAddressPostCode"].ToString() : data["DeliveryAddressPostCode"].ToString(),
                City = data["InvoiceAddressCity"].ToString() != "" ? data["InvoiceAddressCity"].ToString() : data["DeliveryAddressCity"].ToString(),
                CountryCode = data["InvoiceAddressCountryCode"].ToString() != "" ? data["InvoiceAddressCountryCode"].ToString() : data["DeliveryAddressCountryCode"].ToString()
            };
        }
        else {
            order.InvoiceAddress = order.DeliveryAddress;
        }
        order.PaymentToken = null;
        order.OrderStatus = "Pending";
        order.ExportedToErp = false;
        order.Comment = data["Comment"].ToString();

        // Check if the customer is signed in
        if(customer != null) {

            // Update Customer properties
            customer.Type = order.CustomerType;
            customer.PersonId = order.CustomerPersonId;
            customer.VatNumber = order.CustomerVatNumber;
            customer.ContactName = order.CustomerName;
            customer.PhoneNumber = order.CustomerPhone;
            customer.DeliveryAddress = order.DeliveryAddress;
            customer.InvoiceAddress = order.InvoiceAddress;

            // Update the customer
            await this.CustomerService.Update(customer.Id.GetValueOrDefault(), customer);

            // Update the claim
            await HttpContext.SignOutAsync("Customer");
            ClaimsIdentity identity = new ClaimsIdentity("Customer");
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, customer.Id.GetValueOrDefault()));
            identity.AddClaim(new Claim("Customer", JsonSerializer.Serialize<CustomerModel>(customer)));
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync("Customer", principal);
        }

        // Add order items
        order.OrderItems = ShoppingCart.Values.ToList<OrderItemModel>();
       
        // Get order totals
        OrderTotalModel cartTotals = this.CommonService.GetOrderTotals(order.OrderItems);

        // Add totals
        order.TotalWeightGram = cartTotals.TotalWeightGram;
        order.VatSpecification = cartTotals.VatSpecification;
        order.FreightSpecification = cartTotals.FreightSpecification;
        order.FreightTotal = cartTotals.FreightTotal;
        order.SubTotal = cartTotals.SubTotal;
        order.VatTotal = cartTotals.VatTotal;
        order.Rounding = cartTotals.Rounding;
        order.Total = cartTotals.Total;

        // Save the order
        await this.OrderService.Add(order);

        // Update stock levels
        await this.ProductService.UpdateStockQuantity(order.OrderItems, -1);

        // Create attachments
        IList<Stream> streams = new List<Stream>();
        IList<string> fileNames = new List<string>();
        ViewDataDictionary viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
        viewData.Add("DocumentType", "Order");
        viewData.Add("CurrentCulture", new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US")));
        viewData.Add("Order", order);
        Stream order_confirmation = new MemoryStream();
        await this.RenderViewToStream("/Views/Shared/_Order.cshtml", viewData, order_confirmation);
        order_confirmation.Seek(0, SeekOrigin.Begin);
        streams.Add(order_confirmation);
        fileNames.Add("Orderbekraftelse.html");
        viewData["DocumentType"] = "Invoice";
        Stream invoice = new MemoryStream();
        await this.RenderViewToStream("/Views/Shared/_Order.cshtml", viewData, invoice);
        invoice.Seek(0, SeekOrigin.Begin);
        streams.Add(invoice);
        fileNames.Add("Faktura.html");

        // Send an email
        await this.CommonService.SendEmail(this, "info@frodling.se", order.CustomerEmail, "Tack för din order - Frodling.se", 
            "Vi har mottagit din order och kommer att behandla denna så fort vi registrerat en betalning för den här ordern. " 
            + "Orderbekräftelse och faktura bifogas som html-filer i detta e-post. Du kan öppna filerna i en webbläsare. Din order kommer "
            + "ej att behandlas innan det att vi har registrerat en betalning via PayPal eller annat betalningssätt, vid betalning via PayPal kommer detta ske direkt.", 
            streams, fileNames);

        // Generate a secret
        string secret = this.CommonService.GenerateRandomString(new Random(), 20);

        // Remove shopping cart sessions
        HttpContext.Session.Remove("ShoppingCart");
        HttpContext.Session.Remove("StockStatus");
        HttpContext.Session.Remove("CartQuantity");

        // Save an order secret
        HttpContext.Session.Set<string>("OrderSecret", secret);

        // Return a success response
        return Json(data: new ResponseDataModel(true, "", "/kassa/betalning/" + order.Id.GetValueOrDefault() + "?secret=" + System.Net.WebUtility.UrlEncode(secret)));

    } // End of the CreateOrder method

    #endregion

} // End of the class
