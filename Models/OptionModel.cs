using System.Text.Json;


namespace Annytab.Frodling.Models;

// This class represents an option
public class OptionModel {

    #region Variables

    public string? Title { get; set; }
    public string? ProductCodeSuffix { get; set; }
    // public string? MpnSuffix { get; set; }
    // public decimal? PriceAddition { get; set; }
    // public decimal? WeightInGramAddition { get; set; }

    #endregion

    #region Constructors

    // Create a new instance
    public OptionModel() {

        // Set values for instance variables
        this.Title = null;
        this.ProductCodeSuffix = null;
        //this.MpnSuffix = null;
        //this.PriceAddition = null;
        //this.WeightInGramAddition = null;

    } // End of the constructor

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<OptionModel>(this);

    } // End of the ToString method

    #endregion

} // End of class