using MongoDB.Driver;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Annytab.Frodling.Options;

namespace Annytab.Frodling.Controllers.Admin;

// Admin Return Request Controller
[Authorize(AuthenticationSchemes = "Administrator")]
public class ReturnRequestController : BaseController {

    #region Variables

    private readonly ILogger<ReturnRequestController> Logger;
    private readonly ShopOptions ShopOptions;
    private readonly CommonService CommonService;
    private readonly ReturnRequestService ReturnRequestService;
    private readonly IWebHostEnvironment HostingEnvironment;
    private readonly string ImageDirectory;
    
    #endregion

    #region Constructors

    // Creates a new instance
    public ReturnRequestController(IRazorViewEngine view_engine, ILogger<ReturnRequestController> logger, IOptionsSnapshot<ShopOptions> shopOptions, CommonService commonService, 
        ReturnRequestService returnRequestService, IWebHostEnvironment hostingEnvironment) : base(view_engine) {

        // Set values for instance variables
        this.Logger = logger;
        this.ShopOptions = shopOptions.Value;
        this.CommonService = commonService;
        this.ReturnRequestService = returnRequestService;
        this.HostingEnvironment = hostingEnvironment;
        this.ImageDirectory = this.HostingEnvironment.WebRootPath + "/upload/return";
       
    } // End of the constructor

    #endregion

    #region Get methods

    // Get the return request list page
    // GET: /admin/retur
    [HttpGet]
    [Route("/admin/retur")]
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

        // Get return requests
        IList<ReturnRequestModel>? ReturnRequests = null;
        if(kw != "") {
            ReturnRequests = await this.ReturnRequestService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            ReturnRequests = await this.ReturnRequestService.GetList(sf, so, pz, next);
        }
        if(ReturnRequests != null) {
            next = ReturnRequests.Count > 0 ? ReturnRequests.Last().GetFilterValue(sf) : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Returer";
        ViewBag.MetaDescription = "Här hittar du alla begäranden om returer.";
        ViewBag.MetaKeywords = "returer";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/retur";
        ViewBag.CurrentPage = "retur";
        ViewBag.ReturnRequests = ReturnRequests;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/ReturnRequest/Index.cshtml");

    } // End of the Index method

    // Get the edit page
    // GET: /admin/retur/redigera/werwer3dsdsdesf
    [Route("/admin/retur/redigera/{id?}")]
    [HttpGet]
    public async Task<IActionResult> Edit(string id = "") {

        // Get a return request by id
        ReturnRequestModel ReturnRequest = await this.ReturnRequestService.GetOneById(id);

        // Make sure that the return request not is null
        if(ReturnRequest is null) {
            
            // We only allow order edits
            return NotFound();
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Redigera retur";
        ViewBag.MetaDescription = "Här kan du redigera en befintlig begäran om retur.";
        ViewBag.MetaKeywords = "retur";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/retur/redigera";
        ViewBag.CurrentPage = "retur";
        ViewBag.ReturnRequest = ReturnRequest;
        
        // Return the view
        return View("/Views/Admin/ReturnRequest/Edit.cshtml");

    } // End of the Edit method

    #endregion

    #region Post methods

    // Get return requests by keywords
    // Post: /admin/retur
    [HttpPost]
    [Route("/admin/retur")]
    public async Task<IActionResult> Search(IFormCollection data) {

        string kw = data["kw"].ToString();
        Int32 pz = Convert.ToInt32(data["pz"]);
        string sf = data["sf"].ToString();
        string so = data["so"].ToString();
        string next = "";

        // Get orders
        IList<ReturnRequestModel>? ReturnRequests = null;
        if(kw != "") {
            ReturnRequests = await this.ReturnRequestService.GetBySearch(kw, sf, so, pz, next);
        }
        else {
            ReturnRequests = await this.ReturnRequestService.GetList(sf, so, pz, next);
        }
        if(ReturnRequests is not null) {
            next = ReturnRequests.Count > 0 ? ReturnRequests.Last().GetFilterValue(sf) : "";
        }

        // Add data to the layout view
        ViewBag.ShopOptions = this.ShopOptions;
        ViewBag.Title = "Returer";
        ViewBag.MetaDescription = "Här hittar du alla returer.";
        ViewBag.MetaKeywords = "returer";
        ViewBag.MetaRobots = "noindex, follow";
        ViewBag.MetaCanonical = "https://www.frodling.se/admin/retur";
        ViewBag.CurrentPage = "retur";
        ViewBag.ReturnRequests = ReturnRequests;
        ViewBag.Keywords = System.Web.HttpUtility.UrlEncode(kw);
        ViewBag.SortField = System.Web.HttpUtility.UrlEncode(sf);
        ViewBag.SortOrder = System.Web.HttpUtility.UrlEncode(so);
        ViewBag.Next = System.Web.HttpUtility.UrlEncode(next);
        ViewBag.Limit = pz;
        
        // Return the view
        return View("/Views/Admin/ReturnRequest/Index.cshtml");
        
    } // End of the Search method

    // Add or update a return request
    // Post: /admin/retur/redigera
    [HttpPost]
    [Route("/admin/retur/redigera")]
    public async Task<IActionResult> Edit(IFormCollection data) {

        // Get a return request by id
        ReturnRequestModel ReturnRequest = await this.ReturnRequestService.GetOneById(data["Id"].ToString());

        // Make sure that the return request not is null
        if(ReturnRequest is null) {

            // We only allow return request edits
            return NotFound();
        }

        // Update a return request
        ReturnRequest.OrderId = data["OrderId"].ToString();
        ReturnRequest.IssueDate = this.CommonService.ParseValidDateTime(data["IssueDate"].ToString());
        ReturnRequest.Reason = data["Reason"].ToString();
        ReturnRequest.Name = data["Name"].ToString();
        ReturnRequest.Email = data["Email"].ToString();
        ReturnRequest.Message = data["Message"].ToString();
        ReturnRequest.Status = data["Status"].ToString();

        // Create image directory if it does not exist
        System.IO.Directory.CreateDirectory(this.ImageDirectory);

        // Get files to delete
        string?[] images_to_delete = data["DeleteImage"].ToArray();
        Int32 count = images_to_delete != null ? images_to_delete.Length : 0;
        for (int i = 0; i < count; i++) {
            if(System.IO.File.Exists(this.ImageDirectory + "/" + images_to_delete![i])) {
                System.IO.File.Delete(this.ImageDirectory + "/" + images_to_delete![i]);
            }
            if (ReturnRequest.Images != null) {
                ReturnRequest.Images.Remove(images_to_delete![i].GetValueOrDefault());
            }
        }

        // Save files
        foreach (IFormFile file in data.Files) {
            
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
                    image.SaveAsWebp(this.ImageDirectory + "/" + filename, encoder);
                }
            }
        }
        
        // Update the return request
        await this.ReturnRequestService.Update(ReturnRequest.Id.GetValueOrDefault(), ReturnRequest);
        
        // Redirect to list
        return Redirect("/admin/retur");

    } // End of the Edit method

    // Delete a return request
    // Post: /admin/retur/radera
    [HttpPost, HttpDelete]
    [Route("/admin/retur/radera")]
    public async Task<IActionResult> Delete(IFormCollection data) {

        // Get form data
        string?[] requests = data["select"].ToArray();

        // Get count of requests
        Int32 count = requests != null ? requests.Length : 0;

        // Loop requests to delete
        for(int i = 0; i < count; i++) {

            // Get a return request by id
            ReturnRequestModel request = await this.ReturnRequestService.GetOneById(requests![i].GetValueOrDefault());

            // Make sure that the return request not is null
            if(request != null) {

                // Delete images
                if(request.Images != null) {
                    foreach(string name in request.Images) {
                        if(System.IO.File.Exists(this.ImageDirectory + "/" + name)) {
                            System.IO.File.Delete(this.ImageDirectory + "/" + name);
                        }
                    }
                }

                // Delete the order
                await this.ReturnRequestService.Delete(request.Id!.ToString());
            }
        }
        
        // Return the view
        return Json(data: new ResponseDataModel(true, $"Markerade returer har tagits bort!")); 

    } // End of the Delete method

    #endregion

} // End of the class