using MongoDB.Driver;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Options;
using Annytab.Frodling.Models;

namespace Annytab.Frodling.Services;

// This class manages the database
public class MongoService {

    #region Variables
    private readonly ILogger<MongoService> Logger;
    private readonly IMongoDatabase Database;
    private readonly CreateCollectionOptions CollectionOptions;

    #endregion

    #region Constructors

    // Create a new instance
    public MongoService(ILogger<MongoService> logger, IOptions<MongoDatabaseOptions> mongoDatabaseOptions) {

        // Create a logger
        this.Logger = logger;

        // Get a client
        IMongoClient Client = new MongoClient(mongoDatabaseOptions.Value.ConnectionString);

        // Get a database
        this.Database = Client.GetDatabase(mongoDatabaseOptions.Value.DatabaseName);

        // Create a collation
        this.CollectionOptions = new CreateCollectionOptions {
            Capped = false,
            Collation = new Collation("sv", false, CollationCaseFirst.Upper, CollationStrength.Tertiary, true, 
                CollationAlternate.NonIgnorable, CollationMaxVariable.Punctuation, false, false)
        };
        
    } // End of the constructor

    #endregion

    #region Methods

    // Get a collection
    public IMongoCollection<TDocument> GetCollection<TDocument>(string name) {

        // // Get list of collections
        // IAsyncCursor<BsonDocument> Collections = this.Database.ListCollections(new ListCollectionsOptions { Filter = new BsonDocument("name", name) });
        
        // // Check if the collection exists
        // if(Collections.Any()) {

        //     //await this.Database.DropCollectionAsync(name);
        //     //result += "Collection: " + name + " was dropped!";
        //     //this.Logger.LogInformation("Collection: " + name + " exist!");
        // }
        // else {

        //     // Create a collection
        //     this.Database.CreateCollection(name, this.CollectionOptions!);
        //     this.Logger.LogInformation("Collection: " + name + " does not exist and was created!");
        // }

        // Return the collection
        return this.Database.GetCollection<TDocument>(name);

    } // End of the GetCollection method

    // Create indexes
    public async Task<string> CreateIndexes() {

        // Create a string to return
        string result = "--- START: Create Indexes ---" + Environment.NewLine;

        // Administrators
        IMongoCollection<AdministratorModel> AdministratorCollection = this.GetCollection<AdministratorModel>("Administrator");
        await AdministratorCollection.Indexes.DropAllAsync();
        result += "Administrator: " + await AdministratorCollection.Indexes.CreateOneAsync(new CreateIndexModel<AdministratorModel>(
            Builders<AdministratorModel>.IndexKeys.Ascending("Email"), 
            new CreateIndexOptions{
            Name = "idx_email",
            Unique = false,
            Sparse = false
        })) + Environment.NewLine;

        // Customers
        IMongoCollection<CustomerModel> CustomerCollection = this.GetCollection<CustomerModel>("Customer");
        await CustomerCollection.Indexes.DropAllAsync();
        result += "Customer: " + await CustomerCollection.Indexes.CreateOneAsync(new CreateIndexModel<CustomerModel>(
            Builders<CustomerModel>.IndexKeys.Ascending("Email"), 
            new CreateIndexOptions{
            Name = "idx_email",
            Unique = false,
            Sparse = false
        })) + Environment.NewLine;

        // Suppliers
        IMongoCollection<SupplierModel> SupplierCollection = this.GetCollection<SupplierModel>("Supplier");
        await SupplierCollection.Indexes.DropAllAsync();
        result += "Supplier: " + await SupplierCollection.Indexes.CreateOneAsync(new CreateIndexModel<SupplierModel>(
            Builders<SupplierModel>.IndexKeys.Ascending("Email"), 
            new CreateIndexOptions{
            Name = "idx_email",
            Unique = false,
            Sparse = false
        })) + Environment.NewLine;

        // Categories
        IMongoCollection<CategoryModel> CategoryCollection = this.GetCollection<CategoryModel>("Category");
        await CategoryCollection.Indexes.DropAllAsync();
        result += "Category: " + await CategoryCollection.Indexes.CreateOneAsync(new CreateIndexModel<CategoryModel>(
            Builders<CategoryModel>.IndexKeys.Ascending("PageName"), 
            new CreateIndexOptions{
                Name = "idx_page_name",
                Unique = false,
                Sparse = false
        })) + Environment.NewLine;
        result += "Category: " + await CategoryCollection.Indexes.CreateOneAsync(new CreateIndexModel<CategoryModel>(
            Builders<CategoryModel>.IndexKeys.Ascending("ParentCategoryId"), 
            new CreateIndexOptions{
                Name = "idx_parent_category_id",
                Unique = false,
                Sparse = false
        })) + Environment.NewLine;
        result += "Category: " + await CategoryCollection.Indexes.CreateOneAsync(new CreateIndexModel<CategoryModel>(
            Builders<CategoryModel>.IndexKeys.Text("Title").Text("Body").Text("MetaKeywords"), 
            new CreateIndexOptions {
                Name = "idx_search",
                Weights = new MongoDB.Bson.BsonDocument(new Dictionary<string, Int32> {
                    { "Title", 100 },
                    { "Body", 50 },
                    { "MetaKeywords", 20 }
                }),
                Collation = new Collation("simple"),
                DefaultLanguage = "Swedish",
                LanguageOverride = "Language"
        })) + Environment.NewLine;

        // Products
        IMongoCollection<ProductModel> ProductCollection = this.GetCollection<ProductModel>("Product");
        await ProductCollection.Indexes.DropAllAsync();
        result += "Product: " + await ProductCollection.Indexes.CreateOneAsync(new CreateIndexModel<ProductModel>(
            Builders<ProductModel>.IndexKeys.Ascending("PageName"), 
            new CreateIndexOptions{
                Name = "idx_page_name",
                Unique = false,
                Sparse = false
        })) + Environment.NewLine;
        result += "Product: " + await ProductCollection.Indexes.CreateOneAsync(new CreateIndexModel<ProductModel>(
            Builders<ProductModel>.IndexKeys.Ascending("CategoryId"), 
            new CreateIndexOptions{
                Name = "idx_category_id",
                Unique = false,
                Sparse = false
        })) + Environment.NewLine;
        result += "Product: " + await ProductCollection.Indexes.CreateOneAsync(new CreateIndexModel<ProductModel>(
            Builders<ProductModel>.IndexKeys.Text("Title").Text("Body").Text("MetaKeywords").Text("ProductCode"), 
            new CreateIndexOptions {
                Name = "idx_search",
                Weights = new MongoDB.Bson.BsonDocument(new Dictionary<string, Int32> {
                    { "Title", 100 },
                    { "Body", 50 },
                    { "MetaKeywords", 20 },
                    { "ProductCode", 20 }
                }),
                Collation = new Collation("simple"),
                DefaultLanguage = "Swedish",
                LanguageOverride = "Language"
        })) + Environment.NewLine;

        // Orders
        IMongoCollection<OrderModel> OrderCollection = this.GetCollection<OrderModel>("Order");
        await OrderCollection.Indexes.DropAllAsync();
        result += "Order: " + await OrderCollection.Indexes.CreateOneAsync(new CreateIndexModel<OrderModel>(
            Builders<OrderModel>.IndexKeys.Ascending("CustomerId"), 
            new CreateIndexOptions{
                Name = "idx_customer_id",
                Unique = false,
                Sparse = false
        })) + Environment.NewLine;

        // Purchase orders
        IMongoCollection<PurchaseOrderModel> PurchaseOrderCollection = this.GetCollection<PurchaseOrderModel>("PurchaseOrder");
        await PurchaseOrderCollection.Indexes.DropAllAsync();
        result += "PurchaseOrder: " + await PurchaseOrderCollection.Indexes.CreateOneAsync(new CreateIndexModel<PurchaseOrderModel>(
            Builders<PurchaseOrderModel>.IndexKeys.Ascending("SupllierId"), 
            new CreateIndexOptions{
                Name = "idx_supplier_id",
                Unique = false,
                Sparse = false
        })) + Environment.NewLine;

        // Languages
        IMongoCollection<LanguageModel> LanguageCollection = this.GetCollection<LanguageModel>("Language");
        await LanguageCollection.Indexes.DropAllAsync();
        result += "Language: " + await LanguageCollection.Indexes.CreateOneAsync(new CreateIndexModel<LanguageModel>(
            Builders<LanguageModel>.IndexKeys.Ascending("Culture"), 
            new CreateIndexOptions{
                Name = "idx_culture",
                Unique = true,
                Sparse = false
        })) + Environment.NewLine;

        // ReturnRequests
        IMongoCollection<ReturnRequestModel> ReturnRequestCollection = this.GetCollection<ReturnRequestModel>("ReturnRequest");
        await ReturnRequestCollection.Indexes.DropAllAsync();
        result += "ReturnRequest: " + await ReturnRequestCollection.Indexes.CreateOneAsync(new CreateIndexModel<ReturnRequestModel>(
            Builders<ReturnRequestModel>.IndexKeys.Ascending("OrderId"), 
            new CreateIndexOptions{
                Name = "idx_order_id",
                Unique = false,
                Sparse = false
        })) + Environment.NewLine;

        // Write end of message
        result += "--- END: Create Indexes ---";

        // Return the result
        return result;

    } // End of the CreateIndexes method

    #endregion

} // End of the class