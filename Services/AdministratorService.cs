using System.Security.Claims;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Annytab.Frodling.Options;
using Annytab.Frodling.Models;
using Annytab.Frodling.Helpers;

namespace Annytab.Frodling.Services;

// This class handles administrators
public class AdministratorService {

    #region Variables

    private readonly IMongoCollection<AdministratorModel> Collection;
    private readonly IDataProtector DataProtector;

    #endregion

    #region Constructors

    // Create a new instance
    public AdministratorService(IOptionsSnapshot<MongoDatabaseOptions> mongoDatabaseOptions, MongoService mongoService, IDataProtectionProvider provider) {

        // Get a collection
        this.Collection = mongoService.GetCollection<AdministratorModel>("Administrator");
        
        // Get a data protector
        this.DataProtector = provider.CreateProtector("AuthTicket");
        
    } // End of the constructor

    #endregion

    #region Add methods

    // Add a document
    public async Task Add(AdministratorModel model) {

        // Create a document and update the model by reference
        await this.Collection.InsertOneAsync(model);

    } // End of the Add method

    #endregion

    #region Update methods

    // Update an document atomically
    public async Task<UpdateResult> UpdateAtomic(FilterDefinition<AdministratorModel> query, UpdateDefinition<AdministratorModel> update) {

        // Update a document
        return await this.Collection.UpdateOneAsync(query, update);

    } // End of the UpdateAtomic method

    // Update a document by replacement
    public async Task Update(string id, AdministratorModel model) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<AdministratorModel> query = Builders<AdministratorModel>.Filter.Eq("Id", object_id);

        // Replace the document
        await this.Collection.ReplaceOneAsync(query, model);

    } // End of the Update method

    #endregion

    #region Get methods

    // Get one by id
    public async Task<AdministratorModel> GetOneById(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a filter
        FilterDefinition<AdministratorModel> query = Builders<AdministratorModel>.Filter.Eq("Id", object_id);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneById method

    // Get one by email
    public async Task<AdministratorModel> GetOneByEmail(string email) {

        // Create a query
        FilterDefinition<AdministratorModel> query = Builders<AdministratorModel>.Filter.Eq("Email", email);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneByEmail method

    // Get a list with documents
    public async Task<List<AdministratorModel>> GetList(string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<AdministratorModel> filterBuilder = Builders<AdministratorModel>.Filter;
        FilterDefinition<AdministratorModel> query = (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<AdministratorModel> sort = (so == "DESC" ? Builders<AdministratorModel>.Sort.Descending(sf) : Builders<AdministratorModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetList method

    // Get a list with documents by keywords
    public async Task<List<AdministratorModel>> GetBySearch(string kw, string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<AdministratorModel> filterBuilder = Builders<AdministratorModel>.Filter;
        FilterDefinition<AdministratorModel> query = filterBuilder.Text(kw) & (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<AdministratorModel> sort = (so == "DESC" ? Builders<AdministratorModel>.Sort.Descending(sf) : Builders<AdministratorModel>.Sort.Ascending(sf));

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
        FilterDefinition<AdministratorModel> query = Builders<AdministratorModel>.Filter.Eq("Id", object_id);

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

    #region Authorization methods

    // Validates a password for a user
    public async Task<bool> ValidatePassword(AdministratorModel model, string password) {

        // Make sure that the model not is null
        if(model == null) {
            return false;
        }

        // Validate the password
        PasswordVerificationResult verificationResult = PasswordHash.ValidatePassword(password, model.Password!);

        // Respond to the verification result
        if (verificationResult == PasswordVerificationResult.Success) {
            return true;
        }
        else if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded) {
            model.Password = PasswordHash.CreateHash(password);
            await this.Update(model.Id!, model);
            return true;
        }
        else {
            return false;
        }

    } // End of the ValidatePassword method

    // Get the authorization level for an administrator
    public Int32 GetAuthorizationLevel(ClaimsPrincipal user) {

        // Create the int to return
        Int32 level = 0;

        // Make sure that the user not is null
        if(user == null) {
            return level;
        }

        // Get the level
        if(user.IsInRole("Administrator") == true) {
            level = 10;
        }
        else if (user.IsInRole("Editor") == true) {
            level = 9;
        }
        else if (user.IsInRole("User") == true) {
            level = 8;
        }

        // Return the level
        return level;

    } // End of the GetAuthorizationLevel method

    #endregion

} // End of the class