using System.Text.Json;

namespace Annytab.Frodling.Models;

// This class represent response data
public class ResponseDataModel {

    #region variables

    public bool? Success { get; set; }
    public string? Message { get; set; }
    public string? Url { get; set; }

    #endregion

    #region Constructors

    // Create a new instance
    public ResponseDataModel() {
        
        // Set values for instance variables
        this.Success = null;
        this.Message = null;
        this.Url = null;

    } // End of the constructor

    // Create a new instance
    public ResponseDataModel(bool success, string message, string url = "") {

        // Set values for instance variables
        this.Success = success;
        this.Message = message;
        this.Url = url;

    } // End of the constructor

    #endregion

    #region Get methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<ResponseDataModel>(this);

    } // End of the ToString method

    #endregion

} // End of the class