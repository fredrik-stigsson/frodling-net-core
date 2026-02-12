using System.Globalization;
using MongoDB.Driver;
using Annytab.Frodling.Models;

namespace Annytab.Frodling.Services;

// This class handles categories
public class CategoryService {

    #region Variables

    private readonly IMongoCollection<CategoryModel> Collection;

    #endregion

    #region Constructors

    // Creates a new instance
    public CategoryService(MongoService mongoService) {

        // Create a new mongo client
        // IOptionsSnapshot<MongoDatabaseOptions> mongoDatabaseOptions
        // IMongoClient Client = new MongoClient(mongoDatabaseOptions.Value.ConnectionString);
        // IMongoDatabase Database = Client.GetDatabase(mongoDatabaseOptions.Value.DatabaseName);

        // Get the collection
        this.Collection = mongoService.GetCollection<CategoryModel>("Category");

    } // End of the constructor

    #endregion

    #region Add methods

    // Add a document
    public async Task Add(CategoryModel model) {

        // Create a document and update the model by reference
        await this.Collection.InsertOneAsync(model);

    } // End of the Add method
        
    #endregion

    #region Update methods

    // Update a document atomically
    public async Task<UpdateResult> UpdateAtomic(FilterDefinition<CategoryModel> query, UpdateDefinition<CategoryModel> update) {

        //var query = Builders<CategoryModel>.Filter.Eq("i", 10);
        //var update = Builders<CategoryModel>.Update.Set("i", 110);

        // Update a document
        return await this.Collection.UpdateOneAsync(query, update);

    } // End of the UpdateAtomic method

    // Update a document by replacement
    public async Task Update(string id, CategoryModel model) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<CategoryModel> query = Builders<CategoryModel>.Filter.Eq("Id", object_id);

        // Replace the document
        await this.Collection.ReplaceOneAsync(query, model);

    } // End of the Update method
        
    #endregion

    #region Get methods

    // Get one by id
    public async Task<CategoryModel> GetOneById(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);
        
        // Create a filter
        FilterDefinition<CategoryModel> query = Builders<CategoryModel>.Filter.Eq("Id", object_id);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneById method

    // Get one by page name
    public async Task<CategoryModel> GetOneByPageName(string pageName) {

        // Create a query
        FilterDefinition<CategoryModel> query = Builders<CategoryModel>.Filter.Eq("PageName", pageName);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneByPageName method

    // Get a list with documents
    public async Task<List<CategoryModel>> GetByFilter<T>(string name, T? value, string sf = "Title", string so ="ASC") {

        FilterDefinitionBuilder<CategoryModel> filterBuilder = Builders<CategoryModel>.Filter;
        FilterDefinition<CategoryModel> query = filterBuilder.Eq(name, value);
        // if(inactive != null){
        //     query = query & filterBuilder.Eq("Inactive", inactive);
        // }
        SortDefinition<CategoryModel> sort = (so == "DESC" ? Builders<CategoryModel>.Sort.Descending(sf) : Builders<CategoryModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).ToListAsync();

    } // End of the GetByFilter method

    // Get a list with documents
    public async Task<List<CategoryModel>> GetList(string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<CategoryModel> filterBuilder = Builders<CategoryModel>.Filter;
        //var filter = filterBuilder.Gt("i", 50) & filterBuilder.Lte("i", 100);
        FilterDefinition<CategoryModel> query = (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<CategoryModel> sort = (so == "DESC" ? Builders<CategoryModel>.Sort.Descending(sf) : Builders<CategoryModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetList method

    // Get a list with documents by keywords
    public async Task<List<CategoryModel>> GetBySearch(string kw, string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<CategoryModel> filterBuilder = Builders<CategoryModel>.Filter;
        //var filter = filterBuilder.Gt("i", 50) & filterBuilder.Lte("i", 100);
        FilterDefinition<CategoryModel> query = filterBuilder.Text(kw) & (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<CategoryModel> sort = (so == "DESC" ? Builders<CategoryModel>.Sort.Descending(sf) : Builders<CategoryModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetBySearch method

    // Get a menu with items
    public async Task<List<MenuItemModel>> GetMenu() {

        // Create the dictionary to return
        Dictionary<string, CategoryModel> categories = new Dictionary<string, CategoryModel>();

        // Create a query filter
        FilterDefinitionBuilder<CategoryModel> filterBuilder = Builders<CategoryModel>.Filter;
        FilterDefinition<CategoryModel> query = filterBuilder.Empty;

        // Create a sort definition
        SortDefinition<CategoryModel> sort = Builders<CategoryModel>.Sort.Ascending("Title");

        // Get a list
        List<CategoryModel> list = await this.Collection.Find(query).Sort(sort).ToListAsync();

        // Create a list
        List<MenuItemModel> menu = new List<MenuItemModel>();

        // Get parents
        List<CategoryModel> parents = list!.FindAll(x => x.ParentCategoryId! == null);

        // Loop parents
        foreach(CategoryModel parent in parents){
            
            // Create a menu item
            MenuItemModel item = new MenuItemModel {
                Parent = parent,
                Children = new List<MenuItemModel>()
            };
            menu.Add(item);

            // Create a menu hieracy
            this.CreateMenuHieracy(list, item);
        }

        // Return the dictionary
        return menu;

    } // End of the GetMenu method
 
    #endregion

    #region Delete methods
    
    // Delete a document
    public async Task Delete(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<CategoryModel> query = Builders<CategoryModel>.Filter.Eq("Id", object_id);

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

    // A recursive method to create a menu hieracy
    private void CreateMenuHieracy(List<CategoryModel> list, MenuItemModel parent) {

        // Get children
        List<CategoryModel>? children = list!.FindAll(x => x.ParentCategoryId! == parent!.Parent!.Id!);

        if(children.Count > 0){
            foreach(CategoryModel child in children) {

                // Create a menu item
                MenuItemModel item = new MenuItemModel() {
                    Parent = child,
                    Children = new List<MenuItemModel>()
                };

                // Add menu item to parent
                parent!.Children!.Add(item);

                // Add more levels
                CreateMenuHieracy(list, item);
            }
        }

    } // End of the CreateMenuHieracy method

    #endregion

} // End of the class