using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Annytab.Frodling.Models;

// This class represents a supplier
[BsonIgnoreExtraElements]
public class SupplierModel {

    #region Variables

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; } = null;
    public string? Name { get; set; } = null;
    public string? PersonId { get; set; } = null; // Organization id, personal number or SSN
    public string? Email { get; set; } = null;
    public string? ContactName { get; set; } = null;
    public string? PhoneNumber { get; set; } = null;
    public string? Website{ get; set; } = null;
    public string? Bank { get; set; } = null;
    public string? Bankgiro { get; set; } = null;
    public string? Plusgiro { get; set; } = null;
    public string? Bic{ get; set; } = null;
    public string? Iban { get; set; } = null;
    public string? CurrencyCode { get; set; } = null;
    public string? PreDefinedAccount { get; set; } = null;
    public string? TermsOfPayment { get; set; } = null;
    public string? VatType { get; set; } = null;
    public string? VatNumber { get; set; } = null;
    public string? OurReference { get; set; } = null;
    public string? OurCustomerNumber { get; set; } = null;
    public string? Comment { get; set; } = null;
    public AddressModel? InvoiceAddress { get; set; } = null;
    public AddressModel? DeliveryAddress { get; set; } = null;
    
    #endregion

    #region Methods

    // Get a filter value
    public string GetFilterValue(string name) {

        // Create the string to return
        string value = "";

        if(name == "Id" && this.Id != null) {
            value = this.Id.ToString();
        }
        else if (name == "Email" && this.Email != null) {
            value = this.Email.ToString();
        }

        // Return a value
        return value;

    } // End of the GetFilterValue method

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<SupplierModel>(this);

    } // End of the ToString method

    #endregion

} // End of class