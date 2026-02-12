using System.Text.Json;

namespace Annytab.Frodling.Models;

// This class represents a product options model
public class ProductOptionsModel {

    #region Variables

    public string? ProductCode { get; set; }
    public IDictionary<string, string> Options { get; set; }
    
    #endregion

    #region Constructors

    // Create a new instance
    public ProductOptionsModel() {

        // Set values for instance variables
        this.ProductCode = null;
        this.Options = new Dictionary<string, string>();
        
    } // End of the constructor

    // Create a new instance
    public ProductOptionsModel(ProductModel product) {

        // Set values for instance variables
        this.ProductCode = product.ProductCode;
        this.Options = new Dictionary<string, string>();
        
    } // End of the constructor

    #endregion

    #region Methods

    // Create a clone of the model
    public ProductOptionsModel? DeepCopy() {

        string json = JsonSerializer.Serialize<ProductOptionsModel>(this);
        return JsonSerializer.Deserialize<ProductOptionsModel>(json);

    } // End of the DeepCopy method

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<ProductOptionsModel>(this);

    } // End of the ToString method

    #endregion

} // End of class