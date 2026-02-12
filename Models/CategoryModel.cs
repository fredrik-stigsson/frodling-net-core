using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Annytab.Frodling.Models;

// This class represents a category
[BsonIgnoreExtraElements]
public class CategoryModel {

    #region Variables

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    //[BsonElement("Name")]
    public string? Title { get; set; }
    public string? Body { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }
    public string? PageName { get; set; }
    public DateTime? DateAdded { get; set; }
    public DateTime? DateUpdated { get; set; }
    public DateTime? DateLastViewed { get; set; }
    public Int32? PageViews { get; set; }
    public string? ParentCategoryId { get; set; }
    public string? MainImage { get; set; }
    public IList<string>? AdditionalImages { get; set; }

    #endregion

    #region Constructors

    // Create a new instance
    public CategoryModel() {

        // Set values for instance variables
        this.Id = null;
        this.Title = null;
        this.Body = null;
        this.MetaDescription = null;
        this.MetaKeywords = null;
        this.PageName = null;
        this.DateAdded = null;
        this.DateUpdated = null;
        this.DateLastViewed = null;
        this.PageViews = null;
        this.ParentCategoryId = null;
        this.MainImage = null;
        this.AdditionalImages = null;

    } // End of the constructor

    #endregion

    #region Methods

    // Get a filter value
    public string GetFilterValue(string name) {

        // Create the string to return
        string value = "";

        if(name == "Id" && this.Id != null) {
            value = this.Id.ToString();
        }
        else if (name == "Title" && this.Title != null) {
            value = this.Title.ToString();
        }
        else if (name == "DateAdded" && this.DateAdded != null) {
            value = this.DateAdded.Value.ToString();
        }
        else if (name == "DateUpdated" && this.DateUpdated != null) {
            value = this.DateUpdated.Value.ToString();
        }
        else if (name == "PageViews" && this.PageViews != null) {
            value = this.PageViews.Value.ToString();
        }

        // Return a value
        return value;

    } // End of the GetFilterValue method

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<CategoryModel>(this);

    } // End of the ToString method

    #endregion

} // End of class