using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Azure.Documents;
using Microsoft.Azure.Documents.Client;
using Microsoft.Azure.Documents.Linq;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Doxservr.Common.Options;
using Doxservr.Common.Models;

namespace Doxservr.Common.Repositories
{
    /// <summary>
    /// This class represent a database repository for a cosmos document database
    /// </summary>
    public class CosmosDatabaseRepository : ICosmosDatabaseRepository
    {
        #region Variables

        private readonly ILogger logger;
        private readonly CosmosDatabaseOptions options;
        private readonly DocumentClient client;

        #endregion

        #region Constructors

        /// <summary>
        /// Create a new document db repository
        /// </summary>
        public CosmosDatabaseRepository(ILogger<ICosmosDatabaseRepository> logger, IOptions<CosmosDatabaseOptions> options)
        {
            // Set values for instance variables
            this.logger = logger;
            this.options = options.Value;

            // Create a connection policy
            ConnectionPolicy connectionPolicy = new ConnectionPolicy();
            connectionPolicy.RequestTimeout = TimeSpan.FromSeconds(this.options.RequestTimeoutInSeconds);
            connectionPolicy.RetryOptions.MaxRetryAttemptsOnThrottledRequests = this.options.RetryCount;
            connectionPolicy.RetryOptions.MaxRetryWaitTimeInSeconds = this.options.WaitTimeInSeconds;
            connectionPolicy.ConnectionMode = ConnectionMode.Direct;
            connectionPolicy.ConnectionProtocol = Protocol.Tcp;

            // Create a document client
            this.client = new DocumentClient(new Uri(this.options.Uri), this.options.Key, connectionPolicy);

            // Call OpenAsync to avoid startup latency on first request
            this.client.OpenAsync();

        } // End of the constructor

        #endregion

        #region Create methods

        /// <summary>
        /// Create a new database
        /// </summary>
        public async Task<bool> CreateDatabase()
        {
            try
            {
                await client.ReadDatabaseAsync(UriFactory.CreateDatabaseUri(this.options.Database));
            }
            catch (DocumentClientException de)
            {
                if (de.StatusCode == HttpStatusCode.NotFound)
                {
                    await client.CreateDatabaseAsync(new Database { Id = this.options.Database });
                }
                else
                {
                    // Log the exception
                    this.logger.LogError(de, $"Create database: {this.options.Database}", null);
                    return false;
                }
            }

            // Return success
            return true;

        } // End of the CreateDatabase method

        /// <summary>
        /// Create a new collection
        /// </summary>
        public async Task<bool> CreateCollection()
        {
            try
            {
                await client.ReadDocumentCollectionAsync(UriFactory.CreateDocumentCollectionUri(this.options.Database, this.options.Collection));
            }
            catch (DocumentClientException de)
            {
                if (de.StatusCode == HttpStatusCode.NotFound)
                {
                    await client.CreateDocumentCollectionAsync(
                        UriFactory.CreateDatabaseUri(this.options.Database),
                        new DocumentCollection { Id = this.options.Collection },
                        new RequestOptions { OfferThroughput = 1000, PartitionKey = new PartitionKey("/id") });
                }
                else
                {
                    // Log the exception
                    this.logger.LogError(de, $"Create collection: {this.options.Collection}", null);
                    return false;
                }
            }

            // Return success
            return true;

        } // End of the CreateCollection method

        /// <summary>
        /// Add a new document
        /// </summary>
        public async Task<bool> Add<T>(T item)
        {
            try
            {
                // Create the document
                await this.client.CreateDocumentAsync(UriFactory.CreateDocumentCollectionUri(this.options.Database, this.options.Collection), item);
            }
            catch (DocumentClientException de)
            {
                // Log the exception
                this.logger.LogError(de, $"Add", null);
                return false;
            }

            // Return success
            return true;

        } // End of the Add method

        #endregion

        #region Update methods

        /// <summary>
        /// Upsert a document, create or replace
        /// </summary>
        public async Task<bool> Upsert<T>(T item)
        {
            try
            {
                // Upsert the document
                await this.client.UpsertDocumentAsync(UriFactory.CreateDocumentCollectionUri(this.options.Database, this.options.Collection), item);
            }
            catch (DocumentClientException de)
            {
                // Log the exception
                this.logger.LogError(de, $"Upsert", null);
                return false;
            }

            // Return success
            return true;

        } // End of the Upsert method

        /// <summary>
        /// Update a document by replacing it
        /// </summary>
        public async Task<bool> Update<T>(string id, T item)
        {
            try
            {
                await this.client.ReplaceDocumentAsync(UriFactory.CreateDocumentUri(this.options.Database, this.options.Collection, id), item);
            }
            catch (DocumentClientException de)
            {
                // Log the exception
                this.logger.LogError(de, $"Update, id: {id}", null);
                return false;
            }

            // Return success
            return true;

        } // End of the Update method

        /// <summary>
        /// Update a document with a ETag condition
        /// </summary>
        public async Task<bool> Update<T>(string id, T item, string etag)
        {
            try
            {
                // Create an access condition
                AccessCondition ac = new AccessCondition { Condition = etag, Type = AccessConditionType.IfMatch };

                // Update the document
                await this.client.ReplaceDocumentAsync(UriFactory.CreateDocumentUri(this.options.Database, this.options.Collection, id), item, new RequestOptions { AccessCondition = ac });
            }
            catch (DocumentClientException de)
            {
                // Check for exceptions
                if (de.StatusCode == HttpStatusCode.PreconditionFailed)
                {
                    return false;
                }
                else
                {
                    // Log the exception
                    this.logger.LogError(de, $"Update, id: {id}, etag: {etag}", null);
                }
            }

            // Return a success response
            return true;

        } // End of the Update method

        #endregion

        #region Get methods

        /// <summary>
        /// Get a document by id
        /// </summary>
        public async Task<ModelItem<T>> GetById<T>(string id, string partion_key)
        {
            // Create variables to return
            ModelItem<T> model = new ModelItem<T>();

            try
            {
                // Get the response
                DocumentResponse<T> response = await this.client.ReadDocumentAsync<T>(UriFactory.CreateDocumentUri(this.options.Database, this.options.Collection, id), new RequestOptions { PartitionKey = new PartitionKey(partion_key) });

                // Get the post
                model.item = response.Document;
            }
            catch (DocumentClientException de)
            {
                // Log the exception
                this.logger.LogDebug(de, $"GetById", null);
                model.error = true;
            }

            // Return the model
            return model;

        } // End of the GetById method

        /// <summary>
        /// Get a document by id and the ETag for the document
        /// </summary>
        public async Task<ModelItem<T>> GetByIdWithEtag<T>(string id, string partion_key)
        {
            // Create variables to return
            ModelItem<T> model = new ModelItem<T>();

            try
            {
                // Get the response
                ResourceResponse<Document> response = await this.client.ReadDocumentAsync(UriFactory.CreateDocumentUri(this.options.Database, this.options.Collection, id), 
                    new RequestOptions { PartitionKey = new PartitionKey(partion_key) });

                // Get the document
                Document document = response.Resource;

                // Get the etag
                model.etag = document.ETag;

                // Get the post
                model.item = (T)(dynamic)document;
            }
            catch (DocumentClientException de)
            {
                // Log the exception
                this.logger.LogDebug(de, $"GetByIdWithEtag", null);
                model.error = true;
            }

            // Return the model
            return model;

        } // End of the GetByIdWithEtag method

        /// <summary>
        /// Get a document by a query
        /// </summary>
        public async Task<ModelItem<T>> GetByQuery<T>(string sql, SqlParameterCollection parameters)
        {
            // Create variables to return
            ModelItem<T> model = new ModelItem<T>();

            // Set query options
            FeedOptions queryOptions = new FeedOptions { EnableCrossPartitionQuery = true, MaxDegreeOfParallelism = this.options.MaxDegreeOfParallelism, MaxBufferedItemCount = this.options.MaxBufferedItemCount, MaxItemCount = 1 };

            try
            {
                // Create a query
                IDocumentQuery<T> query = this.client.CreateDocumentQuery<T>(UriFactory.CreateDocumentCollectionUri(this.options.Database, this.options.Collection),
                    new SqlQuerySpec
                    {
                        QueryText = sql,
                        Parameters = parameters

                    }, queryOptions).AsDocumentQuery();

                // Get the response
                FeedResponse<T> response = await query.ExecuteNextAsync<T>();

                // Get the post
                foreach (T item in response)
                {
                    model.item = item;
                    break;
                }
            }
            catch (DocumentClientException de)
            {
                // Log the exception
                this.logger.LogError(de, $"GetByQuery", null);
                model.error = true;
            }

            // Return the model
            return model;

        } // End of the GetByQuery method

        /// <summary>
        /// Get a document by a query and the ETag for the document
        /// </summary>
        public async Task<ModelItem<T>> GetByQueryWithEtag<T>(string sql, SqlParameterCollection parameters)
        {
            // Create variables to return
            ModelItem<T> model = new ModelItem<T>();

            // Set query options
            FeedOptions queryOptions = new FeedOptions { EnableCrossPartitionQuery = true, MaxDegreeOfParallelism = this.options.MaxDegreeOfParallelism, MaxBufferedItemCount = this.options.MaxBufferedItemCount, MaxItemCount = 1 };

            try
            {
                // Create a query
                IDocumentQuery<Document> query = this.client.CreateDocumentQuery<Document>(UriFactory.CreateDocumentCollectionUri(this.options.Database, this.options.Collection),
                    new SqlQuerySpec
                    {
                        QueryText = sql,
                        Parameters = parameters

                    }, queryOptions).AsDocumentQuery();

                // Get the response
                FeedResponse<Document> response = await query.ExecuteNextAsync<Document>();

                // Get the post
                foreach (Document item in response)
                {
                    model.item = (T)(dynamic)item;
                    model.etag = item.ETag;
                    break;
                }        
            }
            catch (DocumentClientException de)
            {
                // Log the exception
                this.logger.LogError(de, $"GetByQueryWithEtag", null);
                model.error = true;
            }

            // Return the model
            return model;

        } // End of the GetByQueryWithEtag method

        /// <summary>
        /// Get a list with documents
        /// </summary>
        public async Task<ModelPage<T>> GetListByQuery<T>(string sql, SqlParameterCollection parameters, Int32 page_size, string ct)
        {
            // Make sure that ct not is null
            ct = string.IsNullOrEmpty(ct) ? null : ct;

            // Create variables to return
            ModelPage<T> page = new ModelPage<T>();

            // Set query options
            FeedOptions queryOptions = new FeedOptions { EnableCrossPartitionQuery = true, MaxDegreeOfParallelism = this.options.MaxDegreeOfParallelism, MaxBufferedItemCount = this.options.MaxBufferedItemCount, MaxItemCount = page_size, RequestContinuation = ct };

            try
            {
                // Create the query
                IDocumentQuery<T> query = this.client.CreateDocumentQuery<T>(UriFactory.CreateDocumentCollectionUri(this.options.Database, this.options.Collection),
                    new SqlQuerySpec
                    {
                        QueryText = sql,
                        Parameters = parameters

                    }, queryOptions).AsDocumentQuery();

                // Get the response
                FeedResponse<T> response = await query.ExecuteNextAsync<T>();

                // Get the continuation token
                page.ct = response.ResponseContinuation;

                // Get posts
                page.items = response.ToList<T>();
            }
            catch (DocumentClientException de)
            {
                // Log the exception
                this.logger.LogError(de, $"GetListByQuery", null);
                page.error = true;
            }

            // Return the page
            return page;

        } // End of the GetListByQuery method

        #endregion

        #region Delete methods

        /// <summary>
        /// Delete a document by id
        /// </summary>
        public async Task<bool> DeleteOnId(string id, string partion_key)
        {
            // Create a boolean that indicates success
            bool success = false;

            try
            {
                // Delete a document
                await this.client.DeleteDocumentAsync(UriFactory.CreateDocumentUri(this.options.Database, this.options.Collection, id), new RequestOptions { PartitionKey = new PartitionKey(partion_key) });

                // The delete operation was successful
                success = true;
            }
            catch (DocumentClientException de)
            {
                if (de.StatusCode == HttpStatusCode.NotFound)
                {
                    // The post was not found, do not raise an exception
                    return true;
                }
                else
                {
                    // Log the exception
                    this.logger.LogError(de, $"DeleteOnId", null);
                }
            }

            // Return the success boolean
            return success;

        } // End of the DeleteOnId method

        #endregion

        #region Stored procedures

        /// <summary>
        /// Run a stored procedure
        /// </summary>
        public async Task<string> RunStoredProcedure(string stored_procedure_id, string partion_key, dynamic[] parameters)
        {
            // Create a string to return
            string result = "";

            try
            {
                // Run the stored procedure
                result = await this.client.ExecuteStoredProcedureAsync<string>(UriFactory.CreateStoredProcedureUri(this.options.Database, this.options.Collection, stored_procedure_id), new RequestOptions { PartitionKey = new PartitionKey(partion_key) }, parameters);      
            }
            catch (DocumentClientException de)
            {
                // Log the exception
                this.logger.LogError(de, $"RunStoredProcedure", null);
            }

            // Return the string
            return result;

        } // End of the RunStoredProcedure method

        #endregion

        #region Dispose methods

        /// <summary>
        /// Dispose of the client
        /// </summary>
        public void Dispose()
        {
            this.client.Dispose();

        } // End of the Dispose method

        #endregion

    } // End of the class

} // End of the namespace