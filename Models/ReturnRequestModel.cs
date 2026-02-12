using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Annytab.Frodling.Models;

// This class represents a return request
[BsonIgnoreExtraElements]
public class ReturnRequestModel {

    #region Variables

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; } = null;
    public string? OrderId { get; set; } = null;
    public DateTime? IssueDate { get; set; } = null;
    public string? Reason { get; set; } = null;
    public string? Name { get; set; } = null;
    public string? Email { get; set; } = null;
    public string? Message { get; set; } = null;
    public string? Status { get; set; } = null;
    public IList<string>? Images { get; set; } = null;

    #endregion

    #region Methods

    // Get a filter value
    public string GetFilterValue(string name) {

        // Create the string to return
        string value = "";

        if(name == "Id" && this.Id != null) {
            value = this.Id.ToString();
        }
        else if (name == "OrderId" && this.OrderId != null) {
            value = this.OrderId.ToString();
        }
        else if (name == "Email" && this.Email != null) {
            value = this.Email.ToString();
        }

        // Return a value
        return value;

    } // End of the GetFilterValue method

    // Get status
    public string GetStatus() {

        // Create the string to return
        string value = "Ej angiven";

        if(this.Status == "Pending") {
            value = "Väntande";
        }
        if(this.Status == "InProcess") {
            value = "Under behandling";
        }
        if(this.Status == "Completed") {
            value = "Slutförd";
        }

        // Return a value
        return value;

    } // End of the GetStatus method

    // Get reason
    public string GetReason() {

        // Create the string to return
        string value = "Ej angiven";

        if(this.Reason == "Regret") {
            value = "Ånger";
        }
        if(this.Reason == "Complaint") {
            value = "Reklamation";
        }

        // Return a value
        return value;

    } // End of the GetReason method

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<ReturnRequestModel>(this);

    } // End of the ToString method

    #endregion

} // End of class