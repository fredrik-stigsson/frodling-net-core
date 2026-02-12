using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Annytab.Frodling.Models;

// This class represents an purchase order
[BsonIgnoreExtraElements]
public class PurchaseOrderModel {

    #region Variables

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; } = null;
    public DateTime? IssueDate { get; set; } = null; // Order date
    public string? TermsOfPayment { get; set; } = null;
    public string? SupplierId { get; set; } = null; // A reference to a supplier
    public string? SupplierPersonId { get; set; } = null; // Organization id, personal number or SSN
    public string? SupplierVatType { get; set; } = null;
    public string? SupplierVatNumber { get; set; } = null; // Vat number
    public string? SupplierContactName { get; set; } = null;
    public string? SupplierPhone { get; set; } = null;
    public string? SupplierEmail { get; set; } = null;
    public string? OurReference { get; set; } = null;
    public string? OurCustomerNumber { get; set; } = null;
    public string? CurrencyCode { get; set; } = null;
    public AddressModel? InvoiceAddress { get; set; } = null;
    public AddressModel? DeliveryAddress { get; set; } = null;
    public string? OrderStatus { get; set; } = null;
    public bool? ExportedToErp { get; set; } = null;
    public string? Comment { get; set; } = null;
    public IList<OrderItemModel>? OrderItems { get; set; } = null;

    #endregion

    #region Methods

    // Get a filter value
    public string GetFilterValue(string name) {

        // Create the string to return
        string value = "";

        if(name == "Id" && this.Id != null) {
            value = this.Id.ToString();
        }
        else if (name == "IssueDate" && this.IssueDate != null) {
            value = this.IssueDate.Value.ToString();
        }
        else if (name == "SupplierContactName" && this.SupplierContactName != null) {
            value = this.SupplierContactName.ToString();
        }

        // Return a value
        return value;

    } // End of the GetFilterValue method

    // Get order status
    public string GetOrderStaus() {

        // Create the string to return
        string value = "Ej angiven";

        if(this.OrderStatus == "Pending") {
            value = "Väntande";
        }
        if(this.OrderStatus == "Shipped") {
            value = "Skickad";
        }
        else if (this.OrderStatus == "Delivered") {
            value = "Levererad";
        }
    
        // Return a value
        return value;

    } // End of the GetOrderStaus method

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<PurchaseOrderModel>(this);

    } // End of the ToString method

    #endregion

} // End of class