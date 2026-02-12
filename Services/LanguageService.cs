using System.Text.Json;
using System.Text.Json.Serialization;
using MongoDB.Driver;
using Microsoft.Extensions.Caching.Distributed;
using Annytab.Frodling.Models;

namespace Annytab.Frodling.Services;

// This class handles languages
public class LanguageService {

    #region Variables

    private readonly IDistributedCache DistributedCache;
    private readonly IMongoCollection<LanguageModel> Collection;


    #endregion

    #region Constructors

    // Creates a new instance
    public LanguageService(MongoService mongoService, IDistributedCache distributedCache) {

        // Get the collection
        this.DistributedCache = distributedCache;
        this.Collection = mongoService.GetCollection<LanguageModel>("Language");

    } // End of the constructor

    #endregion

    #region Add methods

    // Add a document
    public async Task Add(LanguageModel model) {

        // Create a document and update the model by reference
        await this.Collection.InsertOneAsync(model);

    } // End of the Add method
        
    #endregion

    #region Update methods

    // Update a document atomically
    public async Task<UpdateResult> UpdateAtomic(FilterDefinition<LanguageModel> query, UpdateDefinition<LanguageModel> update) {

        // Update a document
        return await this.Collection.UpdateOneAsync(query, update);

    } // End of the UpdateAtomic method

    // Update a document by replacement
    public async Task Update(string id, LanguageModel model) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<LanguageModel> query = Builders<LanguageModel>.Filter.Eq("Id", object_id);

        // Replace the document
        await this.Collection.ReplaceOneAsync(query, model);

    } // End of the Update method
        
    #endregion

    #region Get methods

    // Get one by id
    public async Task<LanguageModel> GetOneById(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);
        
        // Create a filter
        FilterDefinition<LanguageModel> query = Builders<LanguageModel>.Filter.Eq("Id", object_id);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneById method

    // Get one by culture
    public async Task<LanguageModel?> GetOneByCulture(string culture) {

        // Create the resource to return
        LanguageModel? model = null;

        // Get the cached settings
        string? data = this.DistributedCache.GetString("Language." + culture);

        if (data == null) {

            // Create a filter
            FilterDefinition<LanguageModel> query = Builders<LanguageModel>.Filter.Eq("Culture", culture);

            // Get a document
            model = await this.Collection.Find(query).FirstOrDefaultAsync();

            // Create cache options
            DistributedCacheEntryOptions cacheEntryOptions = new DistributedCacheEntryOptions();
            cacheEntryOptions.SetSlidingExpiration(TimeSpan.FromMinutes(240));
            cacheEntryOptions.SetAbsoluteExpiration(TimeSpan.FromMinutes(240));

            // Save data in cache
            JsonSerializerOptions options = new() {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            this.DistributedCache.SetString("Language." + culture, JsonSerializer.Serialize<LanguageModel>(model, options), cacheEntryOptions);
        }
        else {
            model = JsonSerializer.Deserialize<LanguageModel>(data.GetValueOrDefault());
        }

        // Return a document
        return model;

    } // End of the GetOneByCulture method

    #endregion

    #region Delete methods
    
    // Delete a document
    public async Task DeleteById(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<LanguageModel> query = Builders<LanguageModel>.Filter.Eq("Id", object_id);

        // Delete a document
        await this.Collection.DeleteOneAsync(query);

    } // End of the Delete method

    // Clear from cache
    public void ClearCache(string type) {

        // Get the data
        string? data = this.DistributedCache.GetString("Language." + type);

        // Only remove the cache if it exists
        if (data != null) {
            this.DistributedCache.Remove("Language." + type);
        }

    } // End of the ClearCache method
        
    #endregion

} // End of the class