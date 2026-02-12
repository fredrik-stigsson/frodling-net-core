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

// Admin Purchase Order Controller
[Authorize(AuthenticationSchemes = "Administrator")]
public class PurchaseOrderController : BaseController {

    #region Variables

    private readonly ILogger<PurchaseOrderController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CommonService CommonService;
    private readonly ProductService ProductService;
    private readonly SupplierService SupplierService;
    private readonly PurchaseOrderService PurchaseOrderService;
    
    #endregion

    #region Constructors

    // Creates a new instance
    public PurchaseOrderController(IRazorViewEngine view_engine, ILogger<PurchaseOrderController> logger, IOptionsSnapshot<ShopOptions> shopOptions, CommonService commonService, 
        ProductService productService, SupplierService supplierService, PurchaseOrderService purchaseOrderService) : base(view_engine) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.CommonService = commonService;
        this.ProductService = productService;
        this.SupplierService = supplierService;
        this.PurchaseOrderService = purchaseOrderService;
       
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the purchase order list page
    // GET: /admin/inkopsorder
    [HttpGet]
    [Route("/admin/inkopsorder")]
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

        // Get purchae orders
        IList<PurchaseOrderModel>? PurchaseOrders = null;
        if(kw != "") {
            PurchaseOrders = await this.PurchaseOrderService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            PurchaseOrders = await this.PurchaseOrderService.GetList(sf, so, pz, next);
        }
        if(PurchaseOrders != null) {
            next = PurchaseOrders.Count > 0 ? PurchaseOrders.Last().GetFilterValue(sf) : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Inköpsordrar";
        ViewBag.MetaDescription = "Här hittar du alla inköpsordrar.";
        ViewBag.MetaKeywords = "inkopsordrar";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/inkopsorder";
        ViewBag.CurrentPage = "inkopsorder";
        ViewBag.PurchaseOrders = PurchaseOrders;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/PurchaseOrder/Index.cshtml");

    } // End of the Index method

    // Get the edit page
    // GET: /admin/inkopsorder/redigera/werwer3dsdsdesf
    [Route("/admin/inkopsorder/redigera/{id?}")]
    [HttpGet]
    public async Task<IActionResult> Edit(string id = "") {

        // Get a purchase order by id
        PurchaseOrderModel PurchaseOrder = await this.PurchaseOrderService.GetOneById(id);

        // Make sure that the purchase order not is null
        if(PurchaseOrder is null) {
            
            // We only allow order edits
            return NotFound();
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Redigera inköpsorder";
        ViewBag.MetaDescription = "Här kan du redigera en befintlig inköpsorder.";
        ViewBag.MetaKeywords = "inköpsorder";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/inkopsorder/redigera";
        ViewBag.CurrentPage = "inkopsorder";
        ViewBag.Suppliers = await this.SupplierService.GetList("Email", "ASC", Int32.MaxValue, "");
        ViewBag.PurchaseOrder = PurchaseOrder;
        
        // Return the view
        return View("/Views/Admin/PurchaseOrder/Edit.cshtml");

    } // End of the Edit method

    // Print a purchase order
    // Get: /admin/inkopsorder/skriv-ut/
    [HttpGet]
    [Route("/admin/inkopsorder/skriv-ut/{id?}")]
    public async Task<IActionResult> PrintPurchaseOrder(string id = "") {

        // Get an order by id
        PurchaseOrderModel PurchaseOrder = await this.PurchaseOrderService.GetOneById(id);
        CultureInfo CurrentCulture = new CultureInfo("sv-SE");

        // Create view data
        ViewDataDictionary viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
        viewData.Add("CurrentCulture", CurrentCulture);
        viewData.Add("PurchaseOrder", PurchaseOrder);

        // Get html
        string html = await this.RenderViewToString("/Views/Shared/_PurchaseOrder.cshtml", viewData);
        
        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Skriv ut inköpsorder";
        ViewBag.MetaDescription = "Här kan du förhandsgranska och skriva ut en inköpsorder.";
        ViewBag.MetaKeywords = "inköpsorder";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/inkopsorder/skriv-ut/";
        ViewBag.CurrentPage = "inkopsorder";
        ViewBag.Body = "Här kan du förhandsgranska och skriva ut en inköpsorder.";
        ViewBag.Html = html;
        
        // Return the view
        return View("/Views/Admin/PurchaseOrder/PrintDocument.cshtml");

    } // End of the PrintPurchaseOrder method

    // Send a purchase order
    // Get: /admin/inkopsorder/skicka
    [HttpGet]
    [Route("/admin/inkopsorder/skicka/{id?}")]
    public async Task<IActionResult> Send(string id = "") {

        // Get a purchase order by id
        PurchaseOrderModel PurchaseOrder = await this.PurchaseOrderService.GetOneById(id);

        // Make sure that the purchase order not is null
        if(PurchaseOrder is null) {
            return NotFound();
        }

        // Make sure that order not has been sent already
        if(PurchaseOrder.OrderStatus == "Shipped") {
            return Json(data: new ResponseDataModel(false, $"Inköpsorder ({PurchaseOrder.Id.GetValueOrDefault()}) har redan skickats."));
        }
        else if (PurchaseOrder.OrderStatus == "Delivered") {
            return Json(data: new ResponseDataModel(false,  $"Inköpsorder ({PurchaseOrder.Id.GetValueOrDefault()}) har redan levererats."));
        }

        // Send an email, but only if status is pending
        if(PurchaseOrder.OrderStatus == "Pending") {
            IList<Stream> streams = new List<Stream>();
            IList<string> fileNames = new List<string>();
            ViewDataDictionary viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
            viewData.Add("CurrentCulture", new CultureInfo(this.ShopOptions.GeneralOptions!.FrontendCulture.GetValueOrDefault("en-US")));
            viewData.Add("PurchaseOrder", PurchaseOrder);
            Stream purchase_order = new MemoryStream();
            await this.RenderViewToStream("/Views/Shared/_PurchaseOrder.cshtml", viewData, purchase_order);
            purchase_order.Seek(0, SeekOrigin.Begin);
            streams.Add(purchase_order);
            fileNames.Add("Inkopsorder.html");
            await this.CommonService.SendEmail(this, 
            "info@frodling.se", 
            PurchaseOrder.SupplierEmail.GetValueOrDefault("info@annytab.se"), 
            "Inköpsorder - Frodling.se", 
            $"Vi önskar att beställa varor i enlighet med bifogad inköpsorder. "
            + "Inköpsorden bifogas som en html-fil i detta meddelande. Du kan öppna filen i en webbläsare.", 
            streams, 
            fileNames);

            // Update order
            FilterDefinition<PurchaseOrderModel> query = Builders<PurchaseOrderModel>.Filter.Eq("Id", PurchaseOrder.Id);
            UpdateDefinition<PurchaseOrderModel>? update = Builders<PurchaseOrderModel>.Update.Set("OrderStatus", "Shipped");
            UpdateResult result = await this.PurchaseOrderService.UpdateAtomic(query, update);
        }

        // Redirect user
        return Json(data: new ResponseDataModel(true, "", "/admin/inkopsorder"));

    } // End of the Send method

    // Deliver a purchase order
    // Get: /admin/inkopsorder/leverera
    [HttpGet]
    [Route("/admin/inkopsorder/leverera/{id?}")]
    public async Task<IActionResult> Deliver(string id = "") {

        // Get a purchase order by id
        PurchaseOrderModel PurchaseOrder = await this.PurchaseOrderService.GetOneById(id);

        // Make sure that the purchase order not is null
        if(PurchaseOrder is null) {
            return NotFound();
        }

         // Make sure that has been shipped
        if(PurchaseOrder.OrderStatus == "Pending") {
            return Json(data: new ResponseDataModel(false, $"Inköpsorder ({PurchaseOrder.Id.GetValueOrDefault()}) har inte skickats ännu."));
        }
        else if(PurchaseOrder.OrderStatus == "Delivered") {
            return Json(data: new ResponseDataModel(false, $"Inköpsorder ({PurchaseOrder.Id.GetValueOrDefault()}) har redan blivit levererad."));
        }

        // Deliver an order if it not has been delivered before
        if(PurchaseOrder.OrderStatus == "Shipped") {

            // Update stock levels
            if(PurchaseOrder.OrderItems != null) {
                await this.ProductService.UpdateStockQuantity(PurchaseOrder.OrderItems, 1, true);
            }

            // Update order
            FilterDefinition<PurchaseOrderModel> query = Builders<PurchaseOrderModel>.Filter.Eq("Id", PurchaseOrder.Id);
            UpdateDefinition<PurchaseOrderModel>? update = Builders<PurchaseOrderModel>.Update.Set("OrderStatus", "Delivered");
            UpdateResult result = await this.PurchaseOrderService.UpdateAtomic(query, update);
        }

        // Redirect user
        return Json(data: new ResponseDataModel(true, "", "/admin/inkopsorder"));

    } // End of the Deliver method

    #endregion

    #region Post methods

    // Get purchase orders by keywords
    // Post: /admin/inkopsorder
    [HttpPost]
    [Route("/admin/inkopsorder")]
    public async Task<IActionResult> Search(IFormCollection data) {

        string kw = data["kw"].ToString();
        Int32 pz = Convert.ToInt32(data["pz"]);
        string sf = data["sf"].ToString();
        string so = data["so"].ToString();
        string next = "";

        // Get purchase orders
        IList<PurchaseOrderModel>? PurchaseOrders = null;
        if(kw != "") {
            PurchaseOrders = await this.PurchaseOrderService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            PurchaseOrders = await this.PurchaseOrderService.GetList(sf, so, pz, next);
        }
        if(PurchaseOrders is not null) {
            next = PurchaseOrders.Count > 0 ? PurchaseOrders.Last().GetFilterValue(sf) : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Inköpsordrar";
        ViewBag.MetaDescription = "Här hittar du alla inköpsordrar.";
        ViewBag.MetaKeywords = "inköpsordrar";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/inkopsorder";
        ViewBag.CurrentPage = "inkopsorder";
        ViewBag.PurchaseOrders = PurchaseOrders;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/PurchaseOrder/Index.cshtml");
        
    } // End of the Search method

    // Add or update an purchase order
    // Post: /admin/inkopsorder/redigera
    [HttpPost]
    [Route("/admin/inkopsorder/redigera")]
    public async Task<IActionResult> Edit(IFormCollection data) {

        // Get an order by id
        PurchaseOrderModel PurchaseOrder = await this.PurchaseOrderService.GetOneById(data["Id"].ToString());

        // Make sure that the purchase order not is null
        if(PurchaseOrder is null) {

            // We only allow order edits
            return NotFound();
        }

        // Update an order
        PurchaseOrder.IssueDate = this.CommonService.ParseValidDateTime(data["IssueDate"].ToString());
        PurchaseOrder.TermsOfPayment = data["TermsOfPayment"].ToString();
        PurchaseOrder.SupplierId = data["SupplierId"].ToString();
        PurchaseOrder.SupplierPersonId = data["SupplierPersonId"].ToString();
        PurchaseOrder.SupplierVatType = data["SupplierVatType"].ToString();
        PurchaseOrder.SupplierVatNumber = data["SupplierVatNumber"].ToString();
        PurchaseOrder.SupplierContactName = data["SupplierContactName"].ToString();
        PurchaseOrder.SupplierPhone = data["SupplierPhone"].ToString();
        PurchaseOrder.SupplierEmail = data["SupplierEmail"].ToString();
        PurchaseOrder.OurReference = data["OurReference"].ToString();
        PurchaseOrder.OurCustomerNumber = data["OurCustomerNumber"].ToString();
        PurchaseOrder.CurrencyCode = data["CurrencyCode"].ToString();
        PurchaseOrder.OrderStatus = data["OrderStatus"].ToString();
        PurchaseOrder.ExportedToErp = Convert.ToBoolean(data["ExportedToErp"]);
        PurchaseOrder.Comment = data["Comment"].ToString();
        PurchaseOrder.InvoiceAddress = new AddressModel {
            Name = data["InvoiceAddressName"].ToString(),
            Line1 = data["InvoiceAddressLine1"].ToString(),
            Line2 = data["InvoiceAddressLine2"].ToString(),
            PostCode = data["InvoiceAddressPostCode"].ToString(),
            City = data["InvoiceAddressCity"].ToString(),
            CountryCode = data["InvoiceAddressCountryCode"].ToString()
        };
        PurchaseOrder.DeliveryAddress = new AddressModel {
            Name = data["DeliveryAddressName"].ToString(),
            Line1 = data["DeliveryAddressLine1"].ToString(),
            Line2 = data["DeliveryAddressLine2"].ToString(),
            PostCode = data["DeliveryAddressPostCode"].ToString(),
            City = data["DeliveryAddressCity"].ToString(),
            CountryCode = data["DeliveryAddressCountryCode"].ToString()
        };
        
        // Get order item values
        string?[] item_product_code = data["OrderItemProductCode"].ToArray();
        string?[] item_quantity = data["OrderItemQuantity"].ToArray();
        string?[] item_unit_price = data["OrderItemUnitPrice"].ToArray();
        Int32 item_count = item_product_code != null ? item_product_code.Length : 0;

        // Create dictionaries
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
        HashSet<OrderItemModel> toRemove = new HashSet<OrderItemModel>();
        if(PurchaseOrder.OrderItems != null && PurchaseOrder.OrderItems.Count >  0) {
            
            // Loop order items
            for(int i = 0; i < PurchaseOrder.OrderItems.Count; i++) {

                // Check if the modified list contains the product code
                if(modified.ContainsKey(PurchaseOrder.OrderItems[i].ProductCode.GetValueOrDefault())) {

                    // Update the order item
                    OrderItemModel o = modified[PurchaseOrder.OrderItems[i].ProductCode.GetValueOrDefault()];
                    PurchaseOrder.OrderItems[i].Quantity = o.Quantity;
                    PurchaseOrder.OrderItems[i].UnitPrice = o.UnitPrice;
                }
                else {

                    // Add order item to remove list
                    toRemove.Add(PurchaseOrder.OrderItems[i]);
                }
            }

            // Remove order items
            foreach(OrderItemModel item in toRemove) {
                PurchaseOrder.OrderItems.Remove(item);
            }
        }
        
        // Update the purchase order
        await this.PurchaseOrderService.Update(PurchaseOrder.Id.GetValueOrDefault(), PurchaseOrder);
        
        // Redirect user
        return Redirect("/admin/inkopsorder");

    } // End of the Edit method

    // Delete a purchase order
    // Post: /admin/inkopsorder/radera
    [HttpPost, HttpDelete]
    [Route("/admin/inkopsorder/radera")]
    public async Task<IActionResult> Delete(IFormCollection data) {

        // Get form data
        string?[] purchase_orders = data["select"].ToArray();

        // Get count of purchase orders
        Int32 count = purchase_orders != null ? purchase_orders.Length : 0;

        // Loop purchase orders to delete
        for(int i = 0; i < count; i++) {

            // Get an order by id
            PurchaseOrderModel PurchaseOrder = await this.PurchaseOrderService.GetOneById(purchase_orders![i].GetValueOrDefault());

            // Make sure that the purchase order not is null
            if(PurchaseOrder != null) {

                // Update stock levels
                if(PurchaseOrder.OrderItems != null && PurchaseOrder.OrderStatus == "Delivered") {
                    await this.ProductService.UpdateStockQuantity(PurchaseOrder.OrderItems, -1);
                }
            
                // Delete the order
                await this.PurchaseOrderService.Delete(PurchaseOrder.Id!.ToString());
            }
        }
        
        // Return the view
        return Json(data: new ResponseDataModel(true, $"Markerade inköpsordrar har tagits bort!")); 

    } // End of the Delete method

    #endregion

} // End of the class