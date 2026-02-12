using MongoDB.Driver;
using Annytab.Frodling.Models;

namespace Annytab.Frodling.Services;

// This class handles return requests
public class ReturnRequestService {

    #region Variables

    private readonly IMongoCollection<ReturnRequestModel> Collection;

    #endregion

    #region Constructors

    // Creates a new instance
    public ReturnRequestService(MongoService mongoService) {

        // Get the collection
        this.Collection = mongoService.GetCollection<ReturnRequestModel>("ReturnRequest");

    } // End of the constructor

    #endregion

    #region Add methods

    // Add a document
    public async Task Add(ReturnRequestModel model) {

        // Create a document and update the model by reference
        await this.Collection.InsertOneAsync(model);

    } // End of the Add method
        
    #endregion

    #region Update methods

    // Update a document atomically
    public async Task<UpdateResult> UpdateAtomic(FilterDefinition<ReturnRequestModel> query, UpdateDefinition<ReturnRequestModel> update) {

        // Update a document
        return await this.Collection.UpdateOneAsync(query, update);

    } // End of the UpdateAtomic method

    // Update a document by replacement
    public async Task Update(string id, ReturnRequestModel model) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<ReturnRequestModel> query = Builders<ReturnRequestModel>.Filter.Eq("Id", object_id);

        // Replace the document
        await this.Collection.ReplaceOneAsync(query, model);

    } // End of the Update method
        
    #endregion

    #region Get methods

    // Get one by id
    public async Task<ReturnRequestModel> GetOneById(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);
        
        // Create a filter
        FilterDefinition<ReturnRequestModel> query = Builders<ReturnRequestModel>.Filter.Eq("Id", object_id);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneById method

    // Get one by order id
    public async Task<ReturnRequestModel> GetOneByOrderId(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);
        
        // Create a filter
        FilterDefinition<ReturnRequestModel> query = Builders<ReturnRequestModel>.Filter.Eq("OrderId", object_id);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneByOrderId method

    // Get a list with documents
    public async Task<List<ReturnRequestModel>> GetList(string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<ReturnRequestModel> filterBuilder = Builders<ReturnRequestModel>.Filter;
        FilterDefinition<ReturnRequestModel> query = (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<ReturnRequestModel> sort = (so == "DESC" ? Builders<ReturnRequestModel>.Sort.Descending(sf) : Builders<ReturnRequestModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetList method

    // Get a list with documents by keywords
    public async Task<List<ReturnRequestModel>> GetBySearch(string kw, string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<ReturnRequestModel> filterBuilder = Builders<ReturnRequestModel>.Filter;
        FilterDefinition<ReturnRequestModel> query = filterBuilder.Text(kw) & (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<ReturnRequestModel> sort = (so == "DESC" ? Builders<ReturnRequestModel>.Sort.Descending(sf) : Builders<ReturnRequestModel>.Sort.Ascending(sf));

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
        FilterDefinition<ReturnRequestModel> query = Builders<ReturnRequestModel>.Filter.Eq("Id", object_id);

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
        else if (name == "IssueDate") {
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