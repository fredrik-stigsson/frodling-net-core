using System.Text.Json;

namespace Annytab.Frodling.Models;

// This class represents an order item
public class OrderItemModel {

    #region Variables

    public string? ProductId { get; set; }
    public string? ProductCode { get; set; }
    public string? ManufacturerCode { get; set; }
    public string? Gtin { get; set; }
    public string? ProductName { get; set; }
    public string? PageName { get; set; }
    public string? VariantImage { get; set; }
    public IDictionary<string, string>? Options { get; set; }
    public decimal? WeightInGram { get; set; }
    public decimal? Quantity { get; set; }
    public string? UnitCode { get; set; }
    public decimal? VatRate { get; set; } // In decimal notation, 0.25 is 25 %
    public decimal? UnitPrice { get; set; }
    public decimal? OrdinaryPrice { get; set; }
    public int? FreightType { get; set; }
    public IList<OrderItemModel>? SubRows { get; set; }
    
    #endregion

    #region Constructors

    // Create a new instance
    public OrderItemModel() {

        // Set values for instance variables
        this.ProductId = null;
        this.ProductCode = null;
        this.ManufacturerCode = null;
        this.Gtin = null;
        this.ProductName = null;
        this.PageName = null;
        this.VariantImage = null;
        this.Options = null;
        this.WeightInGram = null;
        this.Quantity = null;
        this.UnitCode = null;
        this.VatRate = null;
        this.UnitPrice = null;
        this.OrdinaryPrice = null;
        this.FreightType = null;
        this.SubRows = null;

    } // End of the constructor

    #endregion

    #region Methods

    // Create a clone of the model
    public OrderItemModel? DeepCopy() {

        string json = JsonSerializer.Serialize<OrderItemModel>(this);
        return JsonSerializer.Deserialize<OrderItemModel>(json);

    } // End of the DeepCopy method

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<OrderItemModel>(this);

    } // End of the ToString method

    #endregion

} // End of class