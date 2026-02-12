using MongoDB.Driver;
using Annytab.Frodling.Models;

namespace Annytab.Frodling.Services;

// This class handles orders
public class OrderService {

    #region Variables

    private readonly IMongoCollection<OrderModel> Collection;

    #endregion

    #region Constructors

    // Creates a new instance
    public OrderService(MongoService mongoService) {

        // Get the collection
        this.Collection = mongoService.GetCollection<OrderModel>("Order");

    } // End of the constructor

    #endregion

    #region Add methods

    // Add a document
    public async Task Add(OrderModel model) {

        // Create a document and update the model by reference
        await this.Collection.InsertOneAsync(model);

    } // End of the Add method
        
    #endregion

    #region Update methods

    // Update a document atomically
    public async Task<UpdateResult> UpdateAtomic(FilterDefinition<OrderModel> query, UpdateDefinition<OrderModel> update) {

        // Update a document
        return await this.Collection.UpdateOneAsync(query, update);

    } // End of the UpdateAtomic method

    // Update a document by replacement
    public async Task Update(string id, OrderModel model) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<OrderModel> query = Builders<OrderModel>.Filter.Eq("Id", object_id);

        // Replace the document
        await this.Collection.ReplaceOneAsync(query, model);

    } // End of the Update method
        
    #endregion

    #region Get methods

    // Get one by id
    public async Task<OrderModel> GetOneById(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);
        
        // Create a filter
        FilterDefinition<OrderModel> query = Builders<OrderModel>.Filter.Eq("Id", object_id);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneById method

    // Get a list with documents
    public async Task<List<OrderModel>> GetList(string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<OrderModel> filterBuilder = Builders<OrderModel>.Filter;
        FilterDefinition<OrderModel> query = (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<OrderModel> sort = (so == "DESC" ? Builders<OrderModel>.Sort.Descending(sf) : Builders<OrderModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetList method

    // Get a list with documents by keywords
    public async Task<List<OrderModel>> GetBySearch(string kw, string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<OrderModel> filterBuilder = Builders<OrderModel>.Filter;
        FilterDefinition<OrderModel> query = filterBuilder.Text(kw) & (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<OrderModel> sort = (so == "DESC" ? Builders<OrderModel>.Sort.Descending(sf) : Builders<OrderModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetBySearch method

    // Get a list with documents
    public async Task<List<OrderModel>> GetListByCustomer(string customerId, string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<OrderModel> filterBuilder = Builders<OrderModel>.Filter;
        FilterDefinition<OrderModel> query = filterBuilder.Eq("CustomerId", customerId) & (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<OrderModel> sort = (so == "DESC" ? Builders<OrderModel>.Sort.Descending(sf) : Builders<OrderModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetListByCustomer method

    // Get a list with documents by keywords
    public async Task<List<OrderModel>> GetByCustomerAndSearch(string customerId, string kw, string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<OrderModel> filterBuilder = Builders<OrderModel>.Filter;
        FilterDefinition<OrderModel> query = filterBuilder.Eq("CustomerId", customerId) & filterBuilder.Text(kw) & (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<OrderModel> sort = (so == "DESC" ? Builders<OrderModel>.Sort.Descending(sf) : Builders<OrderModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetByCustomerAndSearch method

    #endregion

    #region Delete methods
    
    // Delete a document
    public async Task Delete(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<OrderModel> query = Builders<OrderModel>.Filter.Eq("Id", object_id);

        // Delete a document
        await this.Collection.DeleteOneAsync(query);

    } // End of the Delete method
        
    #endregion

    #region Helper methods

    // Get a filter value
    private dynamic GetFilterValue(string name, string value) {

        if(name == "Id") {
            MongoDB.Bson.ObjectId object_id;
            MongoDB.Bson.ObjectId.TryParse(value, out object_id);
            return object_id;
        }
        else if (name == "IssueDate" || name == "OfferExpiresDate") {
            DateTime result = DateTime.MinValue;
            DateTime.TryParse(value, out result);
            return result;
        }
        else {
            return value;
        }

    } // End of the GetFilterValue method

    #endregion

} // End of the class