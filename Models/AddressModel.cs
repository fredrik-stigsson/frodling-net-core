using System.Text.Json;

namespace Annytab.Frodling.Models;

// This class represents an address
public class AddressModel {

    #region Variables

    public string? Name { get; set; }
    public string? Line1 { get; set; }
    public string? Line2 { get; set; }
    public string? PostCode { get; set; }
    public string? City { get; set; }
    public string? CountryCode { get; set; }

    #endregion

    #region Constructors

    // Create a new instance
    public AddressModel() {

        // Set values for instance variables
        this.Name = null;
        this.Line1 = null;
        this.Line2 = null;
        this.PostCode = null;
        this.City = null;
        this.CountryCode = null;

    } // End of the constructor

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<AddressModel>(this);

    } // End of the ToString method

    // Check if two objects are equal
    public bool Equals(AddressModel? other) {

        if(other == null) {
            return false;
        }
        if(this.Name != other.Name) {
            return false;
        }
        if(this.Line1 != other.Line1) {
            return false;
        }
        if(this.Line2 != other.Line2) {
            return false;
        }
        if(this.PostCode != other.PostCode) {
            return false;
        }
        if(this.City != other.City) {
            return false;
        }
        if(this.CountryCode != other.CountryCode) {
            return false;
        }
        return true;

    } // End of the Equals method

    #endregion

} // End of class