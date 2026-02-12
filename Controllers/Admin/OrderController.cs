using MongoDB.Driver;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers.Admin;

// Admin Order Controller
[Authorize(AuthenticationSchemes = "Administrator")]
public class OrderController : BaseController {

    #region Variables

    private readonly ILogger<OrderController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CommonService CommonService;
    private readonly ProductService ProductService;
    private readonly CustomerService CustomerService;
    private readonly OrderService OrderService;
    private readonly SupplierService SupplierService;
    private readonly PurchaseOrderService PurchaseOrderService;
    private readonly FortnoxService FortnoxService;
    
    #endregion

    #region Constructors

    // Creates a new instance
    public OrderController(IRazorViewEngine view_engine, ILogger<OrderController> logger, IOptionsSnapshot<ShopOptions> shopOptions, CommonService commonService, 
        ProductService productService, CustomerService customerService, OrderService orderService, SupplierService supplierService, 
        PurchaseOrderService purchaseOrderService, FortnoxService fortnoxService) : base(view_engine) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.CommonService = commonService;
        this.ProductService = productService;
        this.CustomerService = customerService;
        this.OrderService = orderService;
        this.SupplierService = supplierService;
        this.PurchaseOrderService = purchaseOrderService;
        this.FortnoxService = fortnoxService;
       
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the order list page
    // GET: /admin/order
    [HttpGet]
    [Route("/admin/order")]
    public async Task<IActionResult> Index() {

        // Get keywords
        string kw = "";
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("kw") == true) {

            kw = ControllerContext.HttpContext.Request.Query["kw"].ToString();
        }

        // Get the sort field
        string sf = "IssueDate";
        if (ControllerContext.HttpContext.Request.Query.ContainsKey("sf") == true) {
            
            sf = ControllerContext.HttpContext.Request.Query["sf"].ToString();
        }

        // Get the sort order
        string so = "DESC";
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

        // Get orders
        IList<OrderModel>? orders = null;
        if(kw != "") {
            orders = await this.OrderService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            orders = await this.OrderService.GetList(sf, so, pz, next);
        }
        if(orders != null) {
            next = orders.Count > 0 ? orders.Last().GetFilterValue(sf) : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Ordrar";
        ViewBag.MetaDescription = "Här hittar du alla ordrar.";
        ViewBag.MetaKeywords = "ordrar";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/order";
        ViewBag.CurrentPage = "order";
        ViewBag.Orders = orders;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/Order/Index.cshtml");

    } // End of the Index method

    // Get the edit page
    // GET: /admin/order/redigera/werwer3dsdsdesf
    [Route("/admin/order/redigera/{id?}")]
    [HttpGet]
    public async Task<IActionResult> Edit(string id = "") {

        // Get a order by id
        OrderModel order = await this.OrderService.GetOneById(id);

        // Make sure that the order not is null
        if(order is null) {
            
            // We only allow order edits
            return NotFound();
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Redigera order";
        ViewBag.MetaDescription = "Här kan du redigera en befintlig order.";
        ViewBag.MetaKeywords = "order";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/order/redigera";
        ViewBag.CurrentPage = "order";
        ViewBag.Customers = await this.CustomerService.GetList("Email", "ASC", Int32.MaxValue, "");
        ViewBag.Order = order;
        
        // Return the view
        return View("/Views/Admin/Order/Edit.cshtml");

    } // End of the Edit method

    // Create purchase orders
    // Get: /admin/order/inkop/lskajdflksjadflk
    [HttpGet]
    [Route("/admin/order/inkop/{id?}")]
    public async Task<IActionResult> Purchase(string id = "") {

        // Get an order by id
        OrderModel Order = await this.OrderService.GetOneById(id);

        // Make sure that the order not is null
        if(Order is null) {
            return NotFound();
        }

        // Make sure that order not has been sent already
        if(Order.OrderItems == null ) {
            return Json(data: new ResponseDataModel(false, $"Order ({Order.Id}) har inga orderrader."));
        }
        else if(Order.OrderStatus == "ReadyToShip") {
            return Json(data: new ResponseDataModel(false, $"Order ({Order.Id}) är redan klar för leverans."));
        }
        else if (Order.OrderStatus == "Shipped") {
            return Json(data: new ResponseDataModel(false, $"Order ({Order.Id}) har redan skickats till kund."));
        }
        else if (Order.OrderStatus == "Completed") {
            return Json(data: new ResponseDataModel(false, $"Order ({Order.Id}) har redan slutförts."));
        }
        else if (Order.OrderStatus == "Canceled" || Order.OrderStatus == "Reclaimed" || Order.OrderStatus == "Repaid") {
            return Json(data: new ResponseDataModel(false, $"Order ({Order.Id}) har avbrutits, reklamerats eller blivit återbetald."));
        }

        // Create a purchase order if status is pending
        // Create a list with suppliers
        IDictionary<string, List<OrderItemModel>> Suppliers = new Dictionary<string, List<OrderItemModel>>();

        // Loop order items
        foreach(OrderItemModel Row in Order.OrderItems) {

            // Check if the product is a bundle product or not
            if(Row.SubRows != null && Row.SubRows.Count > 0) {

                // Loop sub rows
                foreach(OrderItemModel SubRow in Row.SubRows) {

                    // Get the product
                    ProductModel p = await this.ProductService.GetOneById(SubRow.ProductId.GetValueOrDefault());

                    // Make sure that the product can be ordered
                    if(p == null || p.OutOfStockStatus == "In Stock") {
                        continue;
                    }

                    // Add the sub row to the supplier
                    if(p.SupplierId != null) {

                        // Modify the row
                        if(p.VariantData != null && p.VariantData.ContainsKey(SubRow.ProductCode.GetValueOrDefault())) {
                            SubRow.UnitPrice = p.VariantData[SubRow.ProductCode.GetValueOrDefault()].PurchasePrice.GetValueOrDefault();
                            SubRow.Quantity = Row.Quantity.GetValueOrDefault(0M) * SubRow.Quantity.GetValueOrDefault(0M);
                        }
                        
                        // Add row to supplier
                        if(Suppliers.ContainsKey(p.SupplierId)){
                            Suppliers[p.SupplierId].Add(SubRow);
                        }
                        else {
                            Suppliers.Add(p.SupplierId, new List<OrderItemModel>{ SubRow });
                        }
                    }
                }
            }
            else {

                // Get the product
                ProductModel p = await this.ProductService.GetOneById(Row.ProductId.GetValueOrDefault());

                // Make sure that the product can be ordered
                if(p == null || p.OutOfStockStatus == "In Stock") {
                    continue;
                }

                // Add the row to the supplier
                if(p.SupplierId != null) {

                    // Modify the row
                    if(p.VariantData != null && p.VariantData.ContainsKey(Row.ProductCode.GetValueOrDefault())) {
                        Row.UnitPrice = p.VariantData[Row.ProductCode.GetValueOrDefault()].PurchasePrice.GetValueOrDefault();
                    }

                    // Add row to supplier
                    if(Suppliers.ContainsKey(p.SupplierId)){
                        Suppliers[p.SupplierId].Add(Row);
                    }
                    else {
                        Suppliers.Add(p.SupplierId, new List<OrderItemModel>{ Row });
                    }
                }
            }

        } // End of foreach(OrderItemModel Row in Order.OrderItems) loop

        // Loop suppliers
        foreach(KeyValuePair<string, List<OrderItemModel>> Entry in Suppliers) {

            // Get a supplier
            SupplierModel Supplier = await this.SupplierService.GetOneById(Entry.Key);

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
                if(Order.DeliveryAddress != null) {
                    PurchaseOrder.DeliveryAddress = Order.DeliveryAddress;
                }
                else {
                    PurchaseOrder.DeliveryAddress = new AddressModel {
                        Name = "A Name Not Yet Taken AB",
                        Line1 = "Gråsejsvägen 6",
                        PostCode = "30264",
                        City = "Halmstad",
                        CountryCode = "SE"
                    };
                }
                PurchaseOrder.OrderItems = Entry.Value;
                
                // Add a purchase order
                await this.PurchaseOrderService.Add(PurchaseOrder);
            }
        }

        // Update order
        FilterDefinition<OrderModel> query = Builders<OrderModel>.Filter.Eq("Id", Order.Id);
        UpdateDefinition<OrderModel>? update = Builders<OrderModel>.Update.Set("OrderStatus", "ReadyToShip");
        UpdateResult result = await this.OrderService.UpdateAtomic(query, update);

        // Redirect to purchase orders
        return Json(data: new ResponseDataModel(true, "", "/admin/inkopsorder"));

    } // End of the Purchase method

    // Send an order
    // Get: /admin/order/skicka
    [HttpGet]
    [Route("/admin/order/skicka/{id?}")]
    public async Task<IActionResult> Send(string id = "") {

        // Get an order by id
        OrderModel Order = await this.OrderService.GetOneById(id);

        // Make sure that the order not is null
        if(Order is null) {
            return NotFound();
        }

        // Make sure that order is ready to be shipped
        if(Order.OrderStatus == "Pending") {
            return Json(data: new ResponseDataModel(false, $"Order ({Order.Id}) är inte redo att skickas, ordern måste vara klar för leverans först."));
        }
        else if (Order.OrderStatus == "Shipped" || Order.OrderStatus == "Completed") {
            return Json(data: new ResponseDataModel(false,  $"Order ({Order.Id}) har redan skickats till kund."));
        }
        else if (Order.OrderStatus == "Canceled" || Order.OrderStatus == "Reclaimed" || Order.OrderStatus == "Repaid") {
            return Json(data: new ResponseDataModel(false,  $"Order ({Order.Id}) har avbrutits, reklamerats eller blivit återbetald och kan därför inte skickas."));
        }

        // Send an email about the delivery to the customer
        IList<Stream> streams = new List<Stream>();
        IList<string> fileNames = new List<string>();
        ViewDataDictionary viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
        viewData.Add("DocumentType", "DeliveryNote");
        viewData.Add("CurrentCulture", new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US")));
        viewData.Add("Order", Order);
        Stream delivery_note = new MemoryStream();
        await this.RenderViewToStream("/Views/Shared/_Order.cshtml", viewData, delivery_note);
        delivery_note.Seek(0, SeekOrigin.Begin);
        streams.Add(delivery_note);
        fileNames.Add("Foljesedel.html");
        await this.CommonService.SendEmail(this, 
        "info@frodling.se", 
        Order.CustomerEmail.GetValueOrDefault("info@annytab.se"), 
        "Din order har skickats - Frodling.se", 
        $"Din order ({Order.Id}) har nu skickats och är på väg till dig. "
        + "Följesedel bifogas som en html-fil i detta meddelande. Du kan öppna filen i en webbläsare.", 
        streams, 
        fileNames);

        // Update order
        FilterDefinition<OrderModel> query = Builders<OrderModel>.Filter.Eq("Id", Order.Id);
        UpdateDefinition<OrderModel> update = Builders<OrderModel>.Update.Set("OrderStatus", "Shipped");
        UpdateResult result = await this.OrderService.UpdateAtomic(query, update);
        
        // Return a message
        return Json(data: new ResponseDataModel(true, "", "/admin/order"));

    } // End of the Send method

    // Complete an order
    // Get: /admin/order/slutfor
    [HttpGet]
    [Route("/admin/order/slutfor/{id?}")]
    public async Task<IActionResult> Complete(string id = "") {

        // Get an order by id
        OrderModel Order = await this.OrderService.GetOneById(id);

        // Make sure that the order not is null
        if(Order is null) {
            return NotFound();
        }

        // Make sure that order is ready to be completed
        if(Order.OrderStatus == "Pending" || Order.OrderStatus == "ReadyToShip") {
            return Json(data: new ResponseDataModel(false, $"Order ({Order.Id}) är inte redo att slutföras ännu, den måste ha skickats först."));
        }
        else if (Order.OrderStatus == "Completed" || Order.ExportedToErp.GetValueOrDefault(false)) {
            return Json(data: new ResponseDataModel(false, $"Order ({Order.Id}) har redan slutförts och exporterats till ERP."));
        }
        else if (Order.OrderStatus == "Canceled" || Order.OrderStatus == "Reclaimed" || Order.OrderStatus == "Repaid") {
            return Json(data: new ResponseDataModel(false, $"Order ({Order.Id}) har avbrutits, reklamerats eller blivit återbetald och kan därför inte skickas."));
        }

        // Clear log
        this.FortnoxService.ClearLog();

        // Add default values
        await this.FortnoxService.AddDefaultValues();

        // Start logging
        await this.FortnoxService.Log("[START]", $"Slutför order: {Order.Id}.");

        // Add an order
        Fortnox.OrderRoot? model = await this.FortnoxService.AddOrder(Order);

        // Update exported to ERP
        if(model != null && model.Order != null) {

            // Create an invoice
            model = await this.FortnoxService.CreateInvoice(model.Order.DocumentNumber.GetValueOrDefault());

            // Make sure that the order not is null
            if(model != null && model.Order != null) {

                // Bookkeep an invoice
                Fortnox.InvoiceRoot? invoice = await this.FortnoxService.BookkeepInvoice(model.Order.InvoiceReference.GetValueOrDefault());

                // Make sure that the invoice not is null
                if(invoice != null && invoice.Invoice != null) {
                    Fortnox.InvoicePaymentRoot?  payment = await this.FortnoxService.AddInvoicePayment(invoice, Order.PaymentMethod.GetValueOrDefault());

                    // Make sure that payment not is null
                    if(payment != null && payment.InvoicePayment != null) {
                        payment = await this.FortnoxService.BookkeepInvoicePayment(payment.InvoicePayment.Number.GetValueOrDefault());
                    }
                }
            }
        }

        // End logging
        await this.FortnoxService.Log("[END]", $"Slutför order: {Order.Id}.");

        // Update order
        FilterDefinition<OrderModel> query = Builders<OrderModel>.Filter.Eq("Id", Order.Id);
        UpdateDefinition<OrderModel> update = Builders<OrderModel>.Update.Set("OrderStatus", "Completed").Set("ExportedToErp" , true);
        UpdateResult result = await this.OrderService.UpdateAtomic(query, update);

        // Return a message
        return Json(data: new ResponseDataModel(true, await this.FortnoxService.GetLog()));

    } // End of the Complete method

    // Print an order confirmation
    // Get: /admin/order/orderbekraftelse/sakldfjlsakdf
    [HttpGet]
    [Route("/admin/order/orderbekraftelse/{id?}")]
    public async Task<IActionResult> PrintOrderConfirmation(string id = "") {

        // Get an order by id
        OrderModel Order = await this.OrderService.GetOneById(id);
        CultureInfo CurrentCulture = new CultureInfo("sv-SE");

        // Create view data
        ViewDataDictionary viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
        viewData.Add("DocumentType", "Order");
        viewData.Add("CurrentCulture", CurrentCulture);
        viewData.Add("Order", Order);

        // Get html
        string html = await this.RenderViewToString("/Views/Shared/_Order.cshtml", viewData);
        
        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Skriv ut order";
        ViewBag.MetaDescription = "Här kan du förhandsgranska och skriva ut en order.";
        ViewBag.MetaKeywords = "order";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/order/orderbekraftelse/";
        ViewBag.CurrentPage = "order";
        ViewBag.Body = "Här kan du förhandsgranska och skriva ut en order.";
        ViewBag.Html = html;
        
        // Return the view
        return View("/Views/Admin/Order/PrintDocument.cshtml");

    } // End of the PrintOrderConfirmation method

    // Print an invoice
    // Get: /admin/order/faktura/sakldfjlsakdf
    [HttpGet]
    [Route("/admin/order/faktura/{id?}")]
    public async Task<IActionResult> PrintInvoice(string id = "") {

        // Get an order by id
        OrderModel Order = await this.OrderService.GetOneById(id);
        CultureInfo CurrentCulture = new CultureInfo("sv-SE");

        // Create view data
        ViewDataDictionary viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
        viewData.Add("DocumentType", "Invoice");
        viewData.Add("CurrentCulture", CurrentCulture);
        viewData.Add("Order", Order);

        // Get html
        string html = await this.RenderViewToString("/Views/Shared/_Order.cshtml", viewData);
        
        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Skriv ut faktura";
        ViewBag.MetaDescription = "Här kan du förhandsgranska och skriva ut en faktura för en order.";
        ViewBag.MetaKeywords = "order";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/order/faktura/";
        ViewBag.CurrentPage = "order";
        ViewBag.Body = "Här kan du förhandsgranska och skriva ut en faktura.";
        ViewBag.Html = html;
        
        // Return the view
        return View("/Views/Admin/Order/PrintDocument.cshtml");

    } // End of the PrintInvoice method

    #endregion

    #region Post methods

    // Get orders by keywords
    // Post: /admin/order
    [HttpPost]
    [Route("/admin/order")]
    public async Task<IActionResult> Search(IFormCollection data) {

        string kw = data["kw"].ToString();
        Int32 pz = Convert.ToInt32(data["pz"]);
        string sf = data["sf"].ToString();
        string so = data["so"].ToString();
        string next = "";

        // Get orders
        IList<OrderModel>? orders = null;
        if(kw != "") {
            orders = await this.OrderService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            orders = await this.OrderService.GetList(sf, so, pz, next);
        }
        if(orders is not null) {
            next = orders.Count > 0 ? orders.Last().GetFilterValue(sf) : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Ordrar";
        ViewBag.MetaDescription = "Här hittar du alla ordrar.";
        ViewBag.MetaKeywords = "ordrar";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/order";
        ViewBag.CurrentPage = "order";
        ViewBag.Orders = orders;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/Order/Index.cshtml");
        
    } // End of the Search method

    // Add or update an order
    // Post: /admin/order/redigera
    [HttpPost]
    [Route("/admin/order/redigera")]
    public async Task<IActionResult> Edit(IFormCollection data) {

        // Get an order by id
        OrderModel order = await this.OrderService.GetOneById(data["Id"].ToString());

        // Make sure that the order not is null
        if(order is null) {

            // We only allow order edits
            return NotFound();
        }

        // Update an order
        order.DocumentType = data["DocumentType"].ToString(); // Inqury, Quotation or Order
        order.IssueDate = this.CommonService.ParseValidDateTime(data["IssueDate"].ToString());
        order.OfferExpiresDate = this.CommonService.ParseValidDateTime(data["OfferExpiresDate"].ToString());
        order.TermsOfDelivery =  data["TermsOfDelivery"].ToString();
        order.TermsOfPayment =  data["TermsOfPayment"].ToString();
        order.ModeOfDelivery =  data["ModeOfDelivery"].ToString();
        order.PaymentMethod = data["PaymentMethod"].ToString();
        order.CustomerId = data["CustomerId"].ToString();
        order.CustomerPersonId = (String.IsNullOrEmpty(data["CustomerPersonId"]) ? null : data["CustomerPersonId"].ToString());
        order.CustomerVatNumber = data["CustomerVatNumber"].ToString();
        order.CurrencyCode = data["CurrencyCode"].ToString();
        order.CustomerType = data["CustomerType"].ToString();
        order.CustomerName = data["CustomerName"].ToString();
        order.CustomerPhone = data["CustomerPhone"].ToString();
        order.CustomerEmail = data["CustomerEmail"].ToString();
        order.InvoiceAddress = new AddressModel {
            Name = data["InvoiceAddressName"].ToString(),
            Line1 = data["InvoiceAddressLine1"].ToString(),
            Line2 = data["InvoiceAddressLine2"].ToString(),
            PostCode = data["InvoiceAddressPostCode"].ToString(),
            City = data["InvoiceAddressCity"].ToString(),
            CountryCode = data["InvoiceAddressCountryCode"].ToString()
        };
        order.DeliveryAddress = new AddressModel {
            Name = data["DeliveryAddressName"].ToString(),
            Line1 = data["DeliveryAddressLine1"].ToString(),
            Line2 = data["DeliveryAddressLine2"].ToString(),
            PostCode = data["DeliveryAddressPostCode"].ToString(),
            City = data["DeliveryAddressCity"].ToString(),
            CountryCode = data["DeliveryAddressCountryCode"].ToString()
        };
        order.PaymentToken = data["PaymentToken"].ToString();
        order.OrderStatus = data["OrderStatus"].ToString();
        order.ExportedToErp = Convert.ToBoolean(data["ExportedToErp"]);
        order.Paid = Convert.ToBoolean(data["Paid"]);
        order.Comment = data["Comment"].ToString();

        // Get order item values
        string?[] item_product_code = data["OrderItemProductCode"].ToArray();
        string?[] item_quantity = data["OrderItemQuantity"].ToArray();
        string?[] item_unit_price = data["OrderItemUnitPrice"].ToArray();
        Int32 item_count = item_product_code != null ? item_product_code.Length : 0;

        // Create a dictionaries
        IDictionary<string, OrderItemModel> modified = new Dictionary<string, OrderItemModel>();
        for(int i = 0; i < item_count; i++) {

            // Make sure that a product code exists
            if(item_product_code![i] != "") {
                modified.Add(item_product_code![i].GetValueOrDefault(), new OrderItemModel {
                    ProductCode = item_product_code![i],
                    Quantity = this.CommonService.ParseValidDecimal(item_quantity[i].GetValueOrDefault().Replace(",", ".")),
                    UnitPrice = this.CommonService.ParseValidDecimal(item_unit_price[i].GetValueOrDefault().Replace(",", "."))
                });
            }
        }

        // Make sure that order has order items
        IList<OrderItemModel> changed = new List<OrderItemModel>();
        HashSet<OrderItemModel> toRemove = new HashSet<OrderItemModel>();
        if(order.OrderItems != null && order.OrderItems.Count >  0) {
            
            // Loop order items
            for(int i = 0; i < order.OrderItems.Count; i++) {

                // Check if the modified list contains the product code
                if(modified.ContainsKey(order.OrderItems[i].ProductCode.GetValueOrDefault())) {

                    // Update the order item
                    OrderItemModel o = modified[order.OrderItems[i].ProductCode.GetValueOrDefault()];
                    OrderItemModel copy = order.OrderItems[i].DeepCopy()!;
                    copy.Quantity = copy.Quantity - o.Quantity;
                    order.OrderItems[i].Quantity = o.Quantity;
                    order.OrderItems[i].UnitPrice = o.UnitPrice;
                    changed.Add(copy);
                }
                else {

                    // Add order item to remove list
                    toRemove.Add(order.OrderItems[i]);
                }
            }

            // Update stock levels
            await this.ProductService.UpdateStockQuantity(changed, 1);
            await this.ProductService.UpdateStockQuantity(toRemove.ToList(), 1);

            // Remove order items
            foreach(OrderItemModel item in toRemove) {

                order.OrderItems.Remove(item);
            }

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
        }
        
        // Update the order
        await this.OrderService.Update(order.Id.GetValueOrDefault(), order);
        
        // Return a view
        return Redirect("/admin/order");

    } // End of the Edit method

    // Delete an order
    // Post: /admin/order/radera
    [HttpPost, HttpDelete]
    [Route("/admin/order/radera")]
    public async Task<IActionResult> Delete(IFormCollection data) {

        // Get form data
        string?[] orders = data["select"].ToArray();

        // Get count of orders
        Int32 count = orders != null ? orders.Length : 0;

        // Loop order to delete
        for(int i = 0; i < count; i++) {

            // Get an order by id
            OrderModel order = await this.OrderService.GetOneById(orders![i].GetValueOrDefault());

            // Make sure that the order not is null
            if(order != null) {

                // Update stock levels
                if(order.OrderItems != null) {
                    await this.ProductService.UpdateStockQuantity(order.OrderItems, 1);
                }
            
                // Delete the order
                await this.OrderService.Delete(order.Id!.ToString());
            }
        }
        
        // Return the view
        return Json(data: new ResponseDataModel(true, $"Markerade ordrar har tagits bort!")); 

    } // End of the Delete method

    #endregion

} // End of the class