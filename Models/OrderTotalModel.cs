using System.Text.Json;

namespace Annytab.Frodling.Models;

// This class represent order totals
public class OrderTotalModel {

    #region Variables

    public decimal? TotalWeightGram { get; set; }
    public IDictionary<decimal, VatSpecificationModel>? VatSpecification { get; set; }
    public IDictionary<decimal, decimal>? FreightSpecification { get; set; }
    public decimal? FreightTotal { get; set; } // Excluding VAT
    public decimal? SubTotal { get; set; } // Excluding VAT
    public decimal? VatTotal { get; set; }
    public decimal? Rounding { get; set; }
    public decimal? Total { get; set; }
    
    #endregion

    #region Constructors

    // Create a new instance
    public OrderTotalModel() {

        // Set values for instance variables
        this.TotalWeightGram = 0M;
        this.VatSpecification = new Dictionary<decimal, VatSpecificationModel>();
        this.FreightSpecification = new Dictionary<decimal, decimal>();
        this.FreightTotal = 0M;
        this.SubTotal = 0M;
        this.VatTotal = 0M;
        this.Rounding = 0M;
        this.Total = 0M;

    } // End of the constructor

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<OrderTotalModel>(this);

    } // End of the ToString method

    #endregion

} // End of class