using System.Text.Json;

namespace Annytab.Frodling.Models;

// This class represents stock data
public class StockAvailabilityModel {

    #region Variables

    public string? Status { get; set; }
    public string? Message { get; set; }
    public decimal? Quantity { get; set; }

    #endregion

    #region Constructors

    // Create a new instance
    public StockAvailabilityModel() {

        // Set values for instance variables
        this.Status = null;
        this.Message = null;
        this.Quantity = null;

    } // End of the constructor

    // Create a new instance
    public StockAvailabilityModel(string status, string message, decimal quantity = 0M) {

        // Set values for instance variables
        this.Status = status;
        this.Message = message;
        this.Quantity = quantity;

    } // End of the constructor

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<StockAvailabilityModel>(this);

    } // End of the ToString method

    #endregion

} // End of class