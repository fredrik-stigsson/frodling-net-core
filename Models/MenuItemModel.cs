using System.Text.Json;

namespace Annytab.Frodling.Models;

// This class represents a menu item model
public class MenuItemModel {

    #region Variables

    public CategoryModel? Parent { get; set; }
    public List<MenuItemModel>? Children { get; set; }
    
    #endregion

    #region Constructors

    // Create a new instance
    public MenuItemModel() {

        // Set values for instance variables
        this.Parent = null;
        this.Children = null;

    } // End of the constructor

    #endregion

    #region Methods

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<MenuItemModel>(this);

    } // End of the ToString method

    #endregion

} // End of class