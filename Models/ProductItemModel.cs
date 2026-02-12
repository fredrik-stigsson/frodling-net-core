using System.Text.Json;

namespace Annytab.Frodling.Models;

// This class represents an product item
public class ProductItemModel {

    #region Variables

    public string? ProductId { get; set; }
    public string? ProductCode { get; set; }
    public string? ProductName { get; set; }
    public decimal? Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    
    #endregion

    #region Constructors

    // Create a new instance
    public ProductItemModel() {

        // Set values for instance variables
        this.ProductId = null;
        this.ProductCode = null;
        this.ProductName = null;
        this.Quantity = null;
        this.UnitPrice = null;

    } // End of the constructor

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<ProductItemModel>(this);

    } // End of the ToString method

    #endregion

} // End of class