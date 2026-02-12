using System.Text.Json;
using System.Globalization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Annytab.Frodling.Models;

// This class represents a product
[BsonIgnoreExtraElements]
public class ProductModel {

    #region Variables

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; } = null;
    public string? ProductCode { get; set; } = null;
    public string? UnitCode { get; set; } = null;
    public string? Condition { get; set; } = null;
    public decimal? Discount { get; set; } = null; // Percent, 25 is 0.25
    public decimal? ValueAddedTax { get; set; } = null; // Percent, 25 is 0.25
    public string? Brand { get; set; } = null;
    public string? Title { get; set; } = null;
    public string? Body { get; set; } = null;
    public string? MetaDescription { get; set; } = null;
    public string? MetaKeywords { get; set; } = null;
    public string? PageName { get; set; } = null;
    public string? AffiliateLink { get; set; } = null;
    public string? OutOfStockStatus { get; set; } = null;
    public string? SupplierId { get; set; } = null;
    public decimal? PurchaseOrderPoint { get; set; } = null;
    public decimal? PurchaseQuantity { get; set; } = null;
    public string? Location { get; set; } = null;
    public string? MainImage { get; set; } = null;
    public IList<string>? AdditionalImages { get; set; } = null;
    public IList<string>? CategoryId { get; set; } = null;
    public DateTime? DateAdded { get; set; } = null;
    public DateTime? DateUpdated { get; set; } = null;
    public DateTime? DateLastViewed { get; set; } = null;
    public Int32? PageViews { get; set; } = null;
    public decimal? Buys { get; set; } = null;
    public decimal? Rating { get; set; } = null;
    public IList<ProductItemModel>? BundleOfProducts { get; set; } = null;
    public IList<ProductItemModel>? AccessoryProducts { get; set; } = null;
    public IDictionary<string, List<OptionModel>>? Options { get; set; } = null;
    public IDictionary<string, ProductVariantModel>? VariantData { get; set; } = null;
    public string? GoogleProductType { get; set; } = null;
    public int? FreightType { get; set; } = null;
    public bool? Featured { get; set; } = null;
    public bool? NotGoogleShopping { get; set; } = null;
    public bool? Inactive { get; set; } = null;

    // Dynamically added objects
    public IDictionary<ProductItemModel, ProductModel>? BundleOfProductsMapping { get; set; } = null;
    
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
            value = this.DateAdded.GetValueOrDefault().ToString();
        }
        else if (name == "DateUpdated" && this.DateUpdated != null) {
            value = this.DateUpdated.GetValueOrDefault().ToString();
        }
        else if (name == "PageViews" && this.PageViews != null) {
            value = this.PageViews.GetValueOrDefault().ToString();
        }

        // Return a value
        return value;

    } // End of the GetFilterValue method

    // Get stock availability
    public StockAvailabilityModel GetStockAvailability(IDictionary<ProductItemModel, ProductModel>? bundleProducts, CultureInfo currentCulture) {

        // Get quantity in stock
        decimal level = decimal.MaxValue;
        if(this.Inactive == true) {
            return new StockAvailabilityModel("Out Of Stock", "<i class=\"fa-solid fa-circle-xmark fa-fw\" style=\"color: red;\"></i> Ej i lager (inaktiv)", 0);
        }
        else if(bundleProducts != null && bundleProducts.Count > 0) {
            
            foreach(KeyValuePair<ProductItemModel, ProductModel> entry in bundleProducts) {

                // Get stock level
                if(entry.Value.VariantData != null && entry.Value.VariantData.ContainsKey(entry.Value.ProductCode.GetValueOrDefault())) {
                    
                    // Get the quantity
                    decimal q = (entry.Value.VariantData[entry.Value.ProductCode.GetValueOrDefault()].QuantityInStock.GetValueOrDefault(0M) / entry.Key.Quantity.GetValueOrDefault(1M));
                    
                    if(q <= 0M){
                        level = 0M;
                        break;
                    }
                    else if (q < level) {
                        level = q;
                    }
                }
                else {
                    level = 0M;
                    break;
                }
            }

            if(level > 0M) {
                return new StockAvailabilityModel("In Stock", "<i class=\"fa-solid fa-circle-check fa-fw\" style=\"color: green;\"></i> Finns i lager (" + this.GetQuantityString(level, currentCulture) + ")", level); 
            }
        }
        else {

            // Get stock level for variants
            if(this.VariantData != null && this.VariantData.Count > 0) {

                // Check if product has variants
                if(this.VariantData.Count > 1) {

                    level = 0M;
                    foreach(KeyValuePair<string, ProductVariantModel> Entry in this.VariantData) {
                        level += Entry.Value.QuantityInStock.GetValueOrDefault(0M);
                    }

                    if(level > 0M) {
                        return new StockAvailabilityModel("In Stock", "<i class=\"fa-solid fa-circle-check fa-fw\" style=\"color: green;\"></i> Finns i olika varianter (" + this.GetQuantityString(level, currentCulture) + ")", level);
                    }

                }
                else if (this.VariantData.ContainsKey(this.ProductCode.GetValueOrDefault())) {
                    level = this.VariantData[this.ProductCode.GetValueOrDefault()].QuantityInStock.GetValueOrDefault(0M);

                    if(level > 0M) {
                        return new StockAvailabilityModel("In Stock", "<i class=\"fa-solid fa-circle-check fa-fw\" style=\"color: green;\"></i> Finns i lager (" + this.GetQuantityString(level, currentCulture) + ")", level);
                    }
                }
            }  
        }

        switch (this.OutOfStockStatus.GetValueOrDefault("Out Of Stock")){
            case "Out Of Stock":
                return new StockAvailabilityModel("Out Of Stock", "<i class=\"fa-solid fa-circle-xmark fa-fw\" style=\"color: red;\"></i> Ej i lager");
            case "2 - 3 Days":
                return new StockAvailabilityModel("2 - 3 Days", "<i class=\"fa-solid fa-circle-info fa-fw\" style=\"color: #2980B9;\"></i> 2 till 3 dagar");
            case "In Stock":
                return new StockAvailabilityModel("In Stock", "<i class=\"fa-solid fa-circle-check fa-fw\" style=\"color: green;\"></i> I lager");
            case "Made To Order":
                return new StockAvailabilityModel("Made To Order", "<i class=\"fa-solid fa-circle-info fa-fw\" style=\"color: #2980B9;\"></i> Beställningsvara");
            case "Pre-Order":
                return new StockAvailabilityModel("Pre-Order", "<i class=\"fa-solid fa-circle-info fa-fw\" style=\"color: #2980B9;\"></i> Förhandsbeställning");
            default:
                return new StockAvailabilityModel("Out Of Stock", "<i class=\"fa-solid fa-circle-xmark fa-fw\" style=\"color: red;\"></i> Ej i lager");
        }

    } // End of the GetStockAvailability

    private string GetQuantityString(decimal level, CultureInfo currentCulture) {

        if(level > 100M){
            return "100+" + " " + this.UnitCode.GetValueOrDefault("st");
        }
        else {
            return level.ToString("##,0.##", currentCulture) + " " + this.UnitCode.GetValueOrDefault("st");
        }

    } // End of the GetQuantityString method

    // Get stock availability
    public string GetCondition() {

        switch (this.Condition.GetValueOrDefault()){
            case "Refurbished":
                return "Restaurerad";
            case "Used":
                return "Begagnad";
            default:
                return "Ny";
        }

    } // End of the GetCondition method

    // Get a unit
    public string GetUnit() {

        switch (this.UnitCode.GetValueOrDefault()){
            case "g":
                return "Gram";
            case "h":
                return "Timme";
            default:
                return "Styck";
        }

    } // End of the GetUnit method

    // Get a price
    public decimal GetPrice(decimal vatFactor = 1M, decimal discountFactor = 1M) {

        // Get the minimum price
        decimal minPrice = 200000000000M;
        if(this.VariantData != null) {
            foreach(KeyValuePair<string, ProductVariantModel> entry in this.VariantData) {
                if(entry.Value.UnitPrice.GetValueOrDefault(200000000000M) < minPrice) {
                    minPrice = entry.Value.UnitPrice.GetValueOrDefault(200000000000M);
                }
            }
        }

        // Return a price
        return Math.Round(minPrice * vatFactor * discountFactor, 2, MidpointRounding.AwayFromZero);

    } // End of the GetPrice method

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<ProductModel>(this);

    } // End of the ToString method

    #endregion

} // End of class