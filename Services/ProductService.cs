using System.Globalization;
using MongoDB.Driver;
using Annytab.Frodling.Models;

namespace Annytab.Frodling.Services;

// This class handles products
public class ProductService {

    #region Variables

    private readonly IMongoCollection<ProductModel> Collection;

    #endregion

    #region Constructors

    // Creates a new instance
    public ProductService(MongoService mongoService) {

        // Get the collection
        this.Collection = mongoService.GetCollection<ProductModel>("Product");

    } // End of the constructor

    #endregion

    #region Add methods

    // Add a document
    public async Task Add(ProductModel model) {

        // Create a document and update the model by reference
        await this.Collection.InsertOneAsync(model);

    } // End of the Add method
        
    #endregion

    #region Update methods

    // Update a document atomically
    public async Task<UpdateResult> UpdateAtomic(FilterDefinition<ProductModel> query, UpdateDefinition<ProductModel> update) {

        //var query = Builders<ProductModel>.Filter.Eq("i", 10);
        //var update = Builders<ProductModel>.Update.Set("i", 110);

        // Update a document
        return await this.Collection.UpdateOneAsync(query, update);

    } // End of the UpdateAtomic method

    // Update a document by replacement
    public async Task Update(string id, ProductModel model) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<ProductModel> query = Builders<ProductModel>.Filter.Eq("Id", object_id);

        // Replace the document
        await this.Collection.ReplaceOneAsync(query, model);

    } // End of the Update method
        
    #endregion

    #region Get methods

    // Get one by id
    public async Task<ProductModel> GetOneById(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);
        
        // Create a filter
        FilterDefinition<ProductModel> query = Builders<ProductModel>.Filter.Eq("Id", object_id);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneById method

    // Get one by page name
    public async Task<ProductModel> GetOneByPageName(string pageName) {

        // Create a query
        FilterDefinition<ProductModel> query = Builders<ProductModel>.Filter.Eq("PageName", pageName);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneByPageName method

    // Get a list with documents
    public async Task<List<ProductModel>> GetByFilter<T>(string name, T value, string sf = "Title", string so ="ASC") {

        FilterDefinitionBuilder<ProductModel> filterBuilder = Builders<ProductModel>.Filter;
        FilterDefinition<ProductModel> query = filterBuilder.Eq(name, value);
        // if(inactive != null){
        //     query = query & filterBuilder.Eq("Inactive", inactive);
        // }
        SortDefinition<ProductModel> sort = (so == "DESC" ? Builders<ProductModel>.Sort.Descending(sf) : Builders<ProductModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).ToListAsync();

    } // End of the GetByFilter method

    // Get a list with documents
    public async Task<List<ProductModel>> GetList(string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<ProductModel> filterBuilder = Builders<ProductModel>.Filter;
        //var filter = filterBuilder.Gt("i", 50) & filterBuilder.Lte("i", 100);
        FilterDefinition<ProductModel> query = (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<ProductModel> sort = (so == "DESC" ? Builders<ProductModel>.Sort.Descending(sf) : Builders<ProductModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetList method

    // Get a list with documents by keywords
    public async Task<List<ProductModel>> GetBySearch(string kw, string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<ProductModel> filterBuilder = Builders<ProductModel>.Filter;
        //var filter = filterBuilder.Gt("i", 50) & filterBuilder.Lte("i", 100);
        FilterDefinition<ProductModel> query = filterBuilder.Text(kw) & (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<ProductModel> sort = (so == "DESC" ? Builders<ProductModel>.Sort.Descending(sf) : Builders<ProductModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetBySearch method
        
    #endregion

    #region Delete methods
    
    // Delete a document
    public async Task Delete(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<ProductModel> query = Builders<ProductModel>.Filter.Eq("Id", object_id);

        // Delete a document
        await this.Collection.DeleteOneAsync(query);

    } // End of the Delete method
        
    #endregion

    #region Helper methods

    // Get a filter value
    private dynamic GetFilterValue(string name, string value) {

        if (name == "DateAdded" || name == "DateUpdated") {
            DateTime result = DateTime.MinValue;
            DateTime.TryParse(value, out result);
            return result;
        }
        else if (name == "PageViews") {
            if(value != "") {
                Int32 result = Int32.MinValue;
                Int32.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
                return result;
            }
            else {
                return Int32.MinValue;
            }        
        }
        else {
            return value;
        }

    } // End of the GetFilterValue method

    // Update stock quantity
    public async Task<UpdateResult?> UpdateStockQuantity(IList<OrderItemModel> Items, Int32 Multiplier = -1, bool UpdatePurchasePrice = false) {

        // Create the update result to return
        UpdateResult? result = null;

        // Loop order items
        foreach(OrderItemModel Row in Items) {

            // Check if the product is a bundle product or not
            if(Row.SubRows != null && Row.SubRows.Count > 0) {

                // Loop sub rows
                foreach(OrderItemModel SubRow in Row.SubRows) {

                    // Get the product
                    ProductModel p = await this.GetOneById(SubRow.ProductId.GetValueOrDefault());

                    // Make sure that the product exists
                    if(p == null) {
                        continue;
                    }

                    // Get variant data
                    if(p.VariantData != null && p.VariantData.ContainsKey(SubRow.ProductCode.GetValueOrDefault())) {

                        // Get quantites
                        decimal in_stock = p.VariantData[SubRow.ProductCode.GetValueOrDefault()].QuantityInStock.GetValueOrDefault(0M);
                        decimal reduction = SubRow.Quantity.GetValueOrDefault(0M) * Row.Quantity.GetValueOrDefault(0M) * Multiplier;

                        // Only reduce quantity in stock for stock items and products that has a stock surplus
                        if((reduction < 0 && in_stock > 0) || p.OutOfStockStatus == "Out Of Stock") {
                            FilterDefinition<ProductModel>? query = Builders<ProductModel>.Filter.Eq("Id", SubRow.ProductId.GetValueOrDefault());
                            UpdateDefinitionBuilder<ProductModel> update = Builders<ProductModel>.Update;
                            IList<UpdateDefinition<ProductModel>> updates = new List<UpdateDefinition<ProductModel>>();
                            updates.Add(update.Set("VariantData." + SubRow.ProductCode.GetValueOrDefault() +".QuantityInStock" , in_stock + reduction));
                            if(UpdatePurchasePrice == true) {
                                updates.Add(update.Set("VariantData." + SubRow.ProductCode.GetValueOrDefault() +".PurchasePrice" , SubRow.UnitPrice));
                            }
                            result = await this.UpdateAtomic(query, update.Combine(updates));
                        } 
                    }       
                } 
            }
            else {

                // Get the product
                ProductModel p = await this.GetOneById(Row.ProductId.GetValueOrDefault());

                // Make sure that the product exists
                if(p == null) {
                    continue;
                }

                // Get variant data
                if(p.VariantData != null && p.VariantData.ContainsKey(Row.ProductCode.GetValueOrDefault())) {

                    // Get quantites
                    decimal in_stock = p.VariantData[Row.ProductCode.GetValueOrDefault()].QuantityInStock.GetValueOrDefault(0M);
                    decimal reduction = Row.Quantity.GetValueOrDefault(0M) * Multiplier;

                    // Only reduce quantity in stock for stock items and products that has a stock surplus
                    if((reduction < 0 && in_stock > 0) || p.OutOfStockStatus == "Out Of Stock") {
                        FilterDefinition<ProductModel>? query = Builders<ProductModel>.Filter.Eq("Id", Row.ProductId.GetValueOrDefault());
                        UpdateDefinitionBuilder<ProductModel> update = Builders<ProductModel>.Update;
                        IList<UpdateDefinition<ProductModel>> updates = new List<UpdateDefinition<ProductModel>>();
                        updates.Add(update.Set("VariantData." + Row.ProductCode.GetValueOrDefault() +".QuantityInStock", in_stock + reduction));
                        if(UpdatePurchasePrice == true) {
                            updates.Add(update.Set("VariantData." + Row.ProductCode.GetValueOrDefault() +".PurchasePrice", Row.UnitPrice));
                        }
                        result = await this.UpdateAtomic(query, update.Combine(updates));
                    }
                }
            }
        }

        // Return update result
        return result;

    } // End of the UpdateStockQuantity method

    // A recursive method to get stock data permutations
    public void GetVariantDataPermutations(string code, Dictionary<string, string> selected, Int32 index, Dictionary<string, Dictionary<string, string>> output, List<string> keys, List<List<OptionModel>> values) {

        // Get values from lists
        string key = keys[index];
        List<OptionModel> options = values[index];

        // Loop options
        foreach(OptionModel option in options) {

            // Check if we have reached the last level
            if(index < (values.Count - 1)) {

                // Get more permutations
                Dictionary<string, string> dict = new Dictionary<string, string>();
                foreach(KeyValuePair<string, string> entry in selected) {
                    dict.Add(entry.Key, entry.Value);
                }
                dict.Add(key, option.Title.GetValueOrDefault());
                GetVariantDataPermutations(code + option.ProductCodeSuffix, dict, index + 1, output, keys, values);
            }
            else {

                // Add a product variant
                Dictionary<string, string> dict = new Dictionary<string, string>();
                foreach(KeyValuePair<string, string> entry in selected) {
                    dict.Add(entry.Key, entry.Value);
                }
                dict.Add(key, option.Title.GetValueOrDefault());
                output.Add(code + option.ProductCodeSuffix, dict);       
            } 
        }

    } // End of the GetVariantDataPermutations method

    // A recursive method to get variant permutations
    public void GetVariantPermutations(ProductOptionsModel variant, Int32 index, List<ProductOptionsModel> output, IDictionary<string, List<OptionModel>>? productOptions) {

        // Check if the product has options
        if(productOptions != null && productOptions.Count > 0) {
            
            // Get option groups
            List<string> keys = productOptions.Keys.ToList();
            List<List<OptionModel>> values = productOptions.Values.ToList<List<OptionModel>>();

            // Get options
            List<OptionModel> options = values[index];

            // Loop options
            foreach(OptionModel option in options) {

                // Modify the variant
                ProductOptionsModel? modified = variant.DeepCopy();
                modified = modified == null ? new ProductOptionsModel() : modified;
                modified.ProductCode += option.ProductCodeSuffix.GetValueOrDefault();
                modified.Options.Add(keys[index], option.Title.GetValueOrDefault());
                
                // Check if we have reached the last level
                if(index < (values.Count - 1)) {

                    // Get more permutations
                    GetVariantPermutations(modified , index + 1, output, productOptions);
                }
                else {

                    // Add the product to output
                    output.Add(modified);       
                } 
            }
        }
        else {

            // Add the product to output
            output.Add(variant);
        }

    } // End of the GetVariantPermutations method

    #endregion

} // End of the class