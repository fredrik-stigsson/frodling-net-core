using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Microsoft.Azure.Cosmos.Table;
using Doxservr.Common.Entities;
using Doxservr.Common.Options;
using Doxservr.Common.Models;

namespace Doxservr.Common.Repositories
{
    /// <summary>
    /// This class is a container for methods concerning azure table storage
    /// </summary>
    public class AzureTableStorageRepository : IAzureTableStorageRepository
    {
        #region Variables

        private readonly TableStorageOptions options;
        private readonly CloudTableClient client;

        #endregion

        #region Constructors

        /// <summary>
        /// Create a new repository
        /// </summary>
        public AzureTableStorageRepository(IOptions<TableStorageOptions> options)
        {
            // Set options
            this.options = options.Value;

            // Get the storage account
            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(this.options.ConnectionString);

            // Create the table client
            this.client = storageAccount.CreateCloudTableClient();

        } // End of the constructor

        #endregion

        #region Add methods

        /// <summary>
        /// Add a post
        /// </summary>
        public async Task Add<T>(CloudTable table, T post) where T : TableEntity, new()
        {
            // Create the table operation that inserts the post
            TableOperation insertOperation = TableOperation.Insert(post);

            // Execute the insert operation
            await table.ExecuteAsync(insertOperation);

        } // End of the Add method

        /// <summary>
        /// Add many posts in one write
        /// </summary>
        public async Task AddBatch<T>(CloudTable table, IList<T> posts) where T : TableEntity, new()
        {
            // Create the batch operation
            TableBatchOperation batchOperation = new TableBatchOperation();

            // Loop posts
            foreach (T post in posts)
            {
                // Add a post to the batch insert operation
                batchOperation.Insert(post);
            }

            // Execute the insert operation
            await table.ExecuteBatchAsync(batchOperation);

        } // End of the AddBatch method

        #endregion

        #region Update methods

        /// <summary>
        /// Update or add a post
        /// </summary>
        public async Task ReplaceOrInsert<T>(CloudTable table, T post) where T : TableEntity, new()
        {
            // Create an replace or insert operation
            TableOperation replaceOrInsertOperation = TableOperation.InsertOrReplace(post);

            // Execute the operation
            await table.ExecuteAsync(replaceOrInsertOperation);

        } // End of the ReplaceOrInsert method

        /// <summary>
        /// Update a post by replacing it
        /// </summary>
        public async Task Replace<T>(CloudTable table, T post) where T : TableEntity, new()
        {
            // Create a replace operation
            TableOperation replaceOperation = TableOperation.Replace(post);

            // Execute the operation
            await table.ExecuteAsync(replaceOperation);

        } // End of the Replace method

        /// <summary>
        /// Merge or insert a post
        /// </summary>
        public async Task MergeOrInsert<T>(CloudTable table, T post) where T : TableEntity, new()
        {
            // Create a merge or insert operation
            TableOperation mergeOrInsertOperation = TableOperation.InsertOrMerge(post);

            // Execute the replace operation
            await table.ExecuteAsync(mergeOrInsertOperation);

        } // End of the MergeOrInsert method

        /// <summary>
        /// Merge a post
        /// </summary>
        public async Task Merge<T>(CloudTable table, T post) where T : TableEntity, new()
        {
            // Create a merge operation
            TableOperation mergeOperation = TableOperation.Merge(post);

            // Execute the operation
            await table.ExecuteAsync(mergeOperation);

        } // End of the Merge method

        #endregion

        #region Get methods

        /// <summary>
        /// Get one post on id
        /// </summary>
        public async Task<T> GetById<T>(CloudTable table, string partion_key, string row_key) where T : TableEntity, new()
        {
            // Create a retrieve operation
            TableOperation retrieveOperation = TableOperation.Retrieve<T>(partion_key, row_key);

            // Execute the retrieve operation
            TableResult retrievedResult = await table.ExecuteAsync(retrieveOperation);

            // Return the post
            return (T)retrievedResult.Result;

        } // End of the GetById method

        /// <summary>
        /// Get one post by a query
        /// </summary>
        public async Task<T> GetByQuery<T>(CloudTable table, string filter) where T : TableEntity, new()
        {
            // Create the post to return
            T post = null;

            // Create a query operation
            TableQuery<T> query = new TableQuery<T>().Where(filter).Take(1);

            // Get the result
            TableQuerySegment<T> resultSegment = await table.ExecuteQuerySegmentedAsync(query, null);

            // Loop the result
            foreach (T segment in resultSegment.Results)
            {
                // Set the post
                post = segment;
                break;
            }

            // Return the post
            return post;

        } // End of the GetByQuery method

        /// <summary>
        /// Get a list of posts by a query
        /// </summary>
        public async Task<List<T>> GetListByQuery<T>(CloudTable table, string filter, Int32 page_size, TableContinuationToken ct) where T : TableEntity, new()
        {
            // Create the list to return
            List<T> posts = new List<T>();

            // Create a query operation
            TableQuery<T> query = new TableQuery<T>().Where(filter).Take(page_size);

            // Get the result
            TableQuerySegment<T> resultSegment = await table.ExecuteQuerySegmentedAsync(query, ct);

            // Get the continuation token
            ct = resultSegment.ContinuationToken;

            // Loop the result
            foreach (T post in resultSegment.Results)
            {
                // Add the post to the list
                posts.Add(post);
            }

            // Return the list
            return posts;

        } // End of the GetListByQuery method

        /// <summary>
        /// Get all posts in a partion as a key string list
        /// </summary>
        public async Task<KeyStringList> GetKeyStringList(CloudTable table, string partion_key)
        {
            // Create the list to return
            KeyStringList posts = new KeyStringList();

            // Create a query operation
            TableQuery<KeyStringValueRow> query = new TableQuery<KeyStringValueRow>().Where(TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, partion_key));

            // Create a reference to a continuation token
            TableContinuationToken token = null;

            // Loop while the token is different from null
            do
            {
                // Get the result
                TableQuerySegment<KeyStringValueRow> resultSegment = await table.ExecuteQuerySegmentedAsync(query, token);

                // Get the token
                token = resultSegment.ContinuationToken;

                // Loop the result
                foreach (KeyStringValueRow post in resultSegment.Results)
                {
                    // Add the post to the list
                    posts.Add(post.RowKey, post.Value);
                }

            } while (token != null);

            // Return the list
            return posts;

        } // End of the GetKeyStringList method

        #endregion

        #region Delete methods

        /// <summary>
        /// Delete a post on id
        /// </summary>
        public async Task<bool> DeleteOnId<T>(CloudTable table, string partion_key, string row_key) where T : TableEntity, new()
        {
            // Get the account
            T post = await GetById<T>(table, partion_key, row_key);

            if (post != null)
            {
                // Create a delete operation
                TableOperation deleteOperation = TableOperation.Delete(post);

                // Execute the operation
                await table.ExecuteAsync(deleteOperation);

                // Return true
                return true;
            }
            else
            {
                return false;
            }

        } // End of the DeleteOnId method

        #endregion

        #region Helper methods

        /// <summary>
        /// Get a reference to a table
        /// </summary>
        public CloudTable GetCloudTable(string name)
        {
            // Get the table name from the dictionary
            name = this.options.Tables[name];

            // Retrieve a reference to the table.
            CloudTable table = this.client.GetTableReference(name);

            // Create the table if it does not exist
            //await table.CreateIfNotExistsAsync();

            // Return the table
            return table;

        } // End of the GetCloudTable method

        #endregion

        #region Filters

        /// <summary>
        /// Get an equals filter
        /// </summary>
        public string GetEqualsFilter(string column_name, string value)
        {
            // Create a filter
            string filter = TableQuery.GenerateFilterCondition(column_name, QueryComparisons.Equal, value);

            // Return the filter
            return filter;

        } // End of the GetEqualsFilter method

        /// <summary>
        /// Get a starts with filter
        /// </summary>
        public string GetStartsWithFilter(string partion_key, string row_key)
        {
            // Calculate lengths
            var length = partion_key.Length - 1;
            var nextChar = partion_key[length] + 1;
            var startWithEnd = partion_key.Substring(0, length) + (char)nextChar;

            // Create a partion key filter
            var partionKeyFilter = TableQuery.CombineFilters(TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.GreaterThanOrEqual, partion_key),
                TableOperators.And,
                TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.LessThan, startWithEnd));

            // Create a combined filter with row key
            var filter = TableQuery.CombineFilters(partionKeyFilter,
                TableOperators.And,
                TableQuery.GenerateFilterCondition("RowKey", QueryComparisons.Equal, row_key));

            // Return the filter
            return filter;

        } // End of the GetStartsWithFilter

        #endregion

    } // End of the class

} // End of the namespace