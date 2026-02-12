using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Options;

namespace Annytab.Frodling.Models;

// This class represents an order
[BsonIgnoreExtraElements]
public class OrderModel {

    #region Variables

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public string? DocumentType { get; set; } // Inqury, Quotation or Order
    public DateTime? IssueDate { get; set; } // Order date
    public DateTime? OfferExpiresDate { get; set; }
    public string? TermsOfDelivery { get; set; }
    public string? TermsOfPayment { get; set; }
    public string? ModeOfDelivery { get; set; }
    public string? PaymentMethod { get; set; }
    public string? CustomerId { get; set; } // A reference to a customer
    public string? CustomerPersonId { get; set; } // Organization id, personal number or SSN
    public string? CustomerVatNumber { get; set; } // Vat number
    public string? CurrencyCode { get; set; }
    public string? CustomerType { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public string? CustomerEmail { get; set; }
    public AddressModel? InvoiceAddress { get; set; }
    public AddressModel? DeliveryAddress { get; set; }
    public string? PaymentToken { get; set; }
    public string? OrderStatus { get; set; }
    public bool? ExportedToErp { get; set; }
    public decimal? TotalWeightGram { get; set; }
    public string? Comment { get; set; }
    public IList<OrderItemModel>? OrderItems { get; set; }
    [BsonDictionaryOptions(DictionaryRepresentation.ArrayOfArrays)]
    public IDictionary<decimal, decimal>? FreightSpecification { get; set; }
    public decimal? FreightTotal { get; set; }
    public decimal? SubTotal { get; set; }
    public decimal? VatTotal { get; set; }
    public decimal? Rounding { get; set; }
    public decimal? Total { get; set; }
    public bool? Paid { get; set; }
    [BsonDictionaryOptions(DictionaryRepresentation.ArrayOfArrays)]
    public IDictionary<decimal, VatSpecificationModel>? VatSpecification { get; set; }

    #endregion

    #region Constructors

    // Create a new instance
    public OrderModel() {

        // Set values for instance variables
        this.Id = null;
        this.DocumentType = null;
        this.IssueDate = null;
        this.OfferExpiresDate = null;
        this.TermsOfDelivery = null;
        this.TermsOfPayment = null;
        this.ModeOfDelivery = null;
        this.PaymentMethod = null;
        this.CustomerId = null;
        this.CustomerPersonId = null;
        this.CustomerVatNumber = null;
        this.CurrencyCode = null;
        this.CustomerType = null;
        this.CustomerName = null;
        this.CustomerPhone = null;
        this.CustomerEmail = null;
        this.InvoiceAddress = null;
        this.DeliveryAddress = null;
        this.PaymentToken = null;
        this.OrderStatus = null;
        this.ExportedToErp = null;
        this.TotalWeightGram = null;
        this.Comment = null;
        this.OrderItems = null;
        this.FreightSpecification = null;
        this.FreightTotal = null;
        this.SubTotal = null;
        this.VatTotal = null;
        this.Rounding = null;
        this.Total = null;
        this.Paid = null;
        this.VatSpecification = null;

    } // End of the constructor

    #endregion

    #region Methods

    // Get a filter value
    public string GetFilterValue(string name) {

        // Create the string to return
        string value = "";

        if(name == "Id" && this.Id != null) {
            value = this.Id.ToString();
        }
        else if (name == "DocumentType" && this.DocumentType != null) {
            value = this.DocumentType.ToString();
        }
        else if (name == "IssueDate" && this.IssueDate != null) {
            value = this.IssueDate.Value.ToString();
        }
        else if (name == "CustomerName" && this.CustomerName != null) {
            value = this.CustomerName.ToString();
        }

        // Return a value
        return value;

    } // End of the GetFilterValue method

    // Get document type
    public string GetDocumentType(string type) {

        // Create the string to return Inqury or Order
        string value = "Ej angivet";

        if(type == "Inqury") {
            value = "Offertförfrågan";
        }
        else if (type == "Quotation") {
            value = "Offert";
        }
        else if (type == "Order") {
            value = "Orderbekräftelse";
        }
        else if (type == "Invoice") {
            value = "Faktura";
        }
        else if (type == "DeliveryNote") {
            value = "Följesedel";
        }

        // Return a value
        return value;

    } // End of the GetDocumentType method

    // Get payment method
    public string GetPaymentMethod() {

        // Create the string to return
        string value = "Ej angivet";

        if(this.PaymentMethod == "Invoice") {
            value = "Faktura";
        }
        else if (this.PaymentMethod== "Swish") {
            value = "Swish";
        }
        else if (this.PaymentMethod == "Payson") {
            value = "Payson";
        }
        else if (this.PaymentMethod == "PayPal") {
            value = "PayPal";
        }

        // Return a value
        return value;

    } // End of the GetPaymentMethod method

    // Get order status
    public string GetOrderStaus() {

        // Create the string to return
        string value = "Ej angiven";

        if(this.OrderStatus == "Pending") {
            value = "Väntande";
        }
        if(this.OrderStatus == "ReadyToShip") {
            value = "Klar för leverans";
        }
        if(this.OrderStatus == "Shipped") {
            value = "Skickad";
        }
        if(this.OrderStatus == "Completed") {
            value = "Slutförd";
        }
        else if (this.OrderStatus == "Canceled") {
            value = "Annullerad";
        }
        else if (this.OrderStatus == "Reclaimed") {
            value = "Reklamerad";
        }
        else if (this.OrderStatus == "Repaid") {
            value = "Återbetald";
        }
        
        // Return a value
        return value;

    } // End of the GetOrderStaus method

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<OrderModel>(this);

    } // End of the ToString method

    #endregion

} // End of class