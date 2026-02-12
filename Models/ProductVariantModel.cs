using System.Text.Json;

namespace Annytab.Frodling.Models;

// This class represents a product variant
public class ProductVariantModel {

    #region Variables

    public string? ManufacturerCode { get; set; }
    public string? Gtin { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? PurchasePrice { get; set; }
    public decimal? WeightInGram { get; set; }
    public decimal? QuantityInStock { get; set; }
    public string? Image { get; set; }
    public Dictionary<string, string>? Options { get; set; }

    #endregion

    #region Constructors

    // Create a new instance
    public ProductVariantModel() {

        // Set values for instance variables
        this.ManufacturerCode = null;
        this.Gtin = null;
        this.UnitPrice = null;
        this.PurchasePrice = null;
        this.WeightInGram = null;
        this.QuantityInStock = null;
        this.Image = null;
        this.Options = null;

    } // End of the constructor

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<ProductVariantModel>(this);

    } // End of the ToString method

    #endregion

} // End of class