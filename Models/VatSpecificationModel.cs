using System.Text.Json;

namespace Annytab.Frodling.Models;

// This class represents a vat specification
public class VatSpecificationModel {

    #region Variables

    public decimal? TaxableAmount { get; set; }
    public decimal? TaxAmount { get; set; }

    #endregion

    #region Constructors

    // Create a new instance
    public VatSpecificationModel() {

        // Set values for instance variables
        this.TaxableAmount = null;
        this.TaxAmount = null;

    } // End of the constructor

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<VatSpecificationModel>(this);

    } // End of the ToString method

    #endregion

} // End of class