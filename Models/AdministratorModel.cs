using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Annytab.Frodling.Models;

// This class represents an administrator
[BsonIgnoreExtraElements]
public class AdministratorModel {

    #region Variables

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? Role { get; set; }

    #endregion

    #region Constructors

    // Create a new instance
    public AdministratorModel() {

        // Set values for instance variables
        this.Id = null;
        this.Email = null;
        this.Password = null;
        this.Role = null;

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
        else if (name == "Role" && this.Role != null) {
            value = this.Role.ToString();
        }

        // Return a value
        return value;

    } // End of the GetFilterValue method

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<AdministratorModel>(this);

    } // End of the ToString method

    #endregion

} // End of class