using System.Text.Json;

namespace Annytab.Frodling.Models;

// This class represents a bread crumb
public class BreadCrumbModel {

    #region Variables

    public string? Name { get; set; }
    public string? Uri { get; set; }

    #endregion

    #region Constructors

    // Create a new instance
    public BreadCrumbModel() {

        // Set values for instance variables
        this.Name = null;
        this.Uri = null;

    } // End of the constructor

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<BreadCrumbModel>(this);

    } // End of the ToString method

    #endregion

} // End of class