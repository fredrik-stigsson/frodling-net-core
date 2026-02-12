using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Annytab.Frodling.Models;

// This class represents a customer
[BsonIgnoreExtraElements]
public class CustomerModel {

    #region Variables

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? Type { get; set; }
    public string? PersonId { get; set; } // Organization id, personal number or SSN
    public string? VatNumber { get; set; }
    public string? ContactName { get; set; }
    public string? PhoneNumber { get; set; }
    public AddressModel? InvoiceAddress { get; set; }
    public AddressModel? DeliveryAddress { get; set; }
    public bool? Newsletter { get; set; }

    #endregion

    #region Constructors

    // Create a new instance
    public CustomerModel() {

        // Set values for instance variables
        this.Id = null;
        this.Email = null;
        this.Password = null;
        this.Type = null;
        this.PersonId = null;
        this.VatNumber = null;
        this.ContactName = null;
        this.PhoneNumber = null;
        this.InvoiceAddress = null;
        this.DeliveryAddress = null;
        this.Newsletter = null;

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
        else if (name == "Email" && this.Email != null) {
            value = this.Email.ToString();
        }

        // Return a value
        return value;

    } // End of the GetFilterValue method

    // Get customer type
    public string GetCustomerType() {

        // Create the string to return
        string value = "Ej angivet";

        if(this.Type == "Company") {
            value = "Företag";
        }
        else if (this.Type == "Public Sector") {
            value = "Offentlig sektor";
        }
        else if (this.Type == "Private Individual") {
            value = "Privatperson";
        }

        // Return a value
        return value;

    } // End of the GetCustomerType method

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<CustomerModel>(this);

    } // End of the ToString method

    #endregion

} // End of class