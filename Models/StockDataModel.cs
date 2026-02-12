using System.Text.Json;

namespace Annytab.Frodling.Models;

// This class represents stock data
public class StockDataModel {

    #region Variables

    public decimal? Quantity { get; set; }
    public string? Gtin { get; set; }
    public string? Image { get; set; }

    #endregion

    #region Constructors

    // Create a new instance
    public StockDataModel() {

        // Set values for instance variables
        this.Quantity = null;
        this.Gtin = null;
        this.Image = null;

    } // End of the constructor

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<StockDataModel>(this);

    } // End of the ToString method

    #endregion

} // End of class