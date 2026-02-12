using MongoDB.Driver;
using Annytab.Frodling.Models;

namespace Annytab.Frodling.Services;

// This class handles suppliers
public class SupplierService {

    #region Variables

    private readonly IMongoCollection<SupplierModel> Collection;

    #endregion

    #region Constructors

    // Create a new instance
    public SupplierService(MongoService mongoService) {

        // Get a collection
        this.Collection = mongoService.GetCollection<SupplierModel>("Supplier");

    } // End of the constructor

    #endregion

    #region Add methods

    // Add a document
    public async Task Add(SupplierModel model) {

        // Create a document and update the model by reference
        await this.Collection.InsertOneAsync(model);

    } // End of the Add method

    #endregion

    #region Update methods

    // Update an document atomically
    public async Task<UpdateResult> UpdateAtomic(FilterDefinition<SupplierModel> query, UpdateDefinition<SupplierModel> update) {

        // Update a document
        return await this.Collection.UpdateOneAsync(query, update);

    } // End of the UpdateAtomic method

    // Update a document by replacement
    public async Task Update(string id, SupplierModel model) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<SupplierModel> query = Builders<SupplierModel>.Filter.Eq("Id", object_id);

        // Replace the document
        await this.Collection.ReplaceOneAsync(query, model);

    } // End of the Update method

    #endregion

    #region Get methods

    // Get one by id
    public async Task<SupplierModel> GetOneById(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a filter
        FilterDefinition<SupplierModel> query = Builders<SupplierModel>.Filter.Eq("Id", object_id);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneById method

    // Get one by email
    public async Task<SupplierModel> GetOneByEmail(string email) {

        // Create a query
        FilterDefinition<SupplierModel> query = Builders<SupplierModel>.Filter.Eq("Email", email);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneByEmail method

    // Get a list with documents
    public async Task<List<SupplierModel>> GetList(string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<SupplierModel> filterBuilder = Builders<SupplierModel>.Filter;
        FilterDefinition<SupplierModel> query = (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<SupplierModel> sort = (so == "DESC" ? Builders<SupplierModel>.Sort.Descending(sf) : Builders<SupplierModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetList method

    // Get a list with documents by keywords
    public async Task<List<SupplierModel>> GetBySearch(string kw, string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<SupplierModel> filterBuilder = Builders<SupplierModel>.Filter;
        FilterDefinition<SupplierModel> query = filterBuilder.Text(kw) & (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<SupplierModel> sort = (so == "DESC" ? Builders<SupplierModel>.Sort.Descending(sf) : Builders<SupplierModel>.Sort.Ascending(sf));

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
        FilterDefinition<SupplierModel> query = Builders<SupplierModel>.Filter.Eq("Id", object_id);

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