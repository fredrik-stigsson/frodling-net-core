using System;
using System.Collections.Generic;
using System.Globalization;
using MySqlConnector;
using Microsoft.Extensions.Options;
using Annytab.Options;

namespace Annytab.Repositories
{
    /// <summary>
    /// This class represent a database repository for a Microsoft Sql database
    /// </summary>
    public class MySqlRepository : IDatabaseRepository
    {
        #region Variables

        private readonly DatabaseOptions options;
        private readonly Random rnd;

        #endregion

        #region Constructors

        /// <summary>
        /// Create a new sql repository
        /// </summary>
        public MySqlRepository(IOptions<DatabaseOptions> options)
        {
            // Set values for instance variables
            this.options = options.Value;
            this.rnd = new Random();

        } // End of the constructor

        #endregion

        #region Insert methods

        /// <summary>
        /// Insert a post to the database
        /// </summary>
        public void Insert<T>(string sql, IDictionary<string, object> parameters, out T value)
        {
            // Create the variable to return
            value = default(T);

            // The using block is used to call dispose automatically, even if there is a exception
            using (MySqlConnection cn = new MySqlConnection(this.options.connection_string))
            {
                // The using block is used to call dispose automatically, even if there is a exception
                using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                {
                    // Add parameters
                    foreach (KeyValuePair<string, object> entry in parameters)
                    {
                        cmd.Parameters.AddWithValue(entry.Key, entry.Value);
                    }

                    // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                    // avoid having our application crash in such cases
                    try
                    {
                        // Open the connection
                        cn.Open();

                        // Execute the insert
                        value = (T)cmd.ExecuteScalar();

                    }
                    catch (MySqlException)
                    {
                        throw;
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }

        } // End of the Insert method

        /// <summary>
        /// Insert a post to the database
        /// </summary>
        public void Insert(string sql, IDictionary<string, object> parameters)
        {
            // The using block is used to call dispose automatically even if there is a exception.
            using (MySqlConnection cn = new MySqlConnection(this.options.connection_string))
            {
                // The Using block is used to call dispose automatically even if there is a exception.
                using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                {
                    // Add parameters
                    foreach (KeyValuePair<string, object> entry in parameters)
                    {
                        cmd.Parameters.AddWithValue(entry.Key, entry.Value);
                    }

                    // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                    // avoid having our application crash in such cases
                    try
                    {
                        // Open the connection
                        cn.Open();

                        // Execute the insert
                        cmd.ExecuteNonQuery();

                    }
                    catch (MySqlException)
                    {
                        throw;
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }

        } // End of the Insert method

        #endregion

        #region Update methods

        /// <summary>
        /// Update a post in the database
        /// </summary>
        public void Update(string sql, IDictionary<string, object> parameters)
        {
            // The using block is used to call dispose automatically even if there is a exception.
            using (MySqlConnection cn = new MySqlConnection(this.options.connection_string))
            {
                // The Using block is used to call dispose automatically even if there is a exception.
                using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                {
                    // Add parameters
                    foreach (KeyValuePair<string, object> entry in parameters)
                    {
                        cmd.Parameters.AddWithValue(entry.Key, entry.Value);
                    }

                    // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                    // avoid having our application crash in such cases
                    try
                    {
                        // Open the connection
                        cn.Open();

                        // Execute the insert
                        cmd.ExecuteNonQuery();

                    }
                    catch (MySqlException)
                    {
                        throw;
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }

        } // End of the Update method

        #endregion

        #region Count methods

        /// <summary>
        /// Count the number of posts
        /// </summary>
        public T GetCount<T>(string sql, IDictionary<string, object> parameters)
        {
            // Create the variable to return
            T count = default(T);

            // The using block is used to call dispose automatically even if there are an exception.
            using (MySqlConnection cn = new MySqlConnection(this.options.connection_string))
            {
                // The using block is used to call dispose automatically even if there are an exception.
                using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                {
                    // Add parameters
                    foreach (KeyValuePair<string, object> entry in parameters)
                    {
                        cmd.Parameters.AddWithValue(entry.Key, entry.Value);
                    }

                    // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                    // avoid having our application crash in such cases.
                    try
                    {
                        // Open the connection
                        cn.Open();

                        // Execute the select statment
                        count = (T)Convert.ChangeType(cmd.ExecuteScalar(), typeof(T), CultureInfo.InvariantCulture);

                    }
                    catch (MySqlException)
                    {
                        throw;
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }

            // Return the count
            return count;

        } // End of the GetCount method

        #endregion

        #region Get methods

        /// <summary>
        /// Get a value as the type specified
        /// </summary>
        public T GetValue<T>(string sql, IDictionary<string, object> parameters)
        {
            // Create the value to return
            T value = default(T);

            // The using block is used to call dispose automatically even if there is a exception.
            using (MySqlConnection cn = new MySqlConnection(this.options.connection_string))
            {
                // The using block is used to call dispose automatically even if there is a exception.
                using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                {
                    // Add parameters
                    foreach (KeyValuePair<string, object> entry in parameters)
                    {
                        cmd.Parameters.AddWithValue(entry.Key, entry.Value);
                    }

                    // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                    // avoid having our application crash in such cases.
                    try
                    {
                        // Open the connection.
                        cn.Open();

                        // Get the value
                        value = (T)cmd.ExecuteScalar();
                    }
                    catch (MySqlException)
                    {
                        throw;
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }

            // Return the value
            return value;

        } // End of the GetValue method

        /// <summary>
        /// Get a model as the type specfied
        /// </summary>
        public T GetModel<T>(string sql, IDictionary<string, object> parameters)
        {
            // Create the post to return
            T post = default(T);

            // The using block is used to call dispose automatically even if there are an exception.
            using (MySqlConnection cn = new MySqlConnection(this.options.connection_string))
            {
                // The using block is used to call dispose automatically even if there are an exception.
                using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                {
                    // Add parameters
                    foreach (KeyValuePair<string, object> entry in parameters)
                    {
                        cmd.Parameters.AddWithValue(entry.Key, entry.Value);
                    }

                    // Create a SqlDataReader
                    MySqlDataReader reader = null;

                    // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                    // avoid having our application crash in such cases.
                    try
                    {
                        // Open the connection.
                        cn.Open();

                        // Fill the reader with one row of data.
                        reader = cmd.ExecuteReader();

                        // Loop through the reader as long as there is something to read and add values
                        while (reader.Read())
                        {
                            post = (T)Activator.CreateInstance(typeof(T), reader);
                        }
                    }
                    catch (MySqlException)
                    {
                        throw;
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                    finally
                    {
                        // Call dispose when done reading to avoid memory leakage
                        if (reader != null)
                            reader.Dispose();
                    }
                }
            }

            // Return the post
            return post;

        } // End of the GetModel method

        /// <summary>
        /// Get a list with models
        /// </summary>
        public IList<T> GetModelList<T>(string sql, IDictionary<string, object> parameters, Int32 listSize)
        {
            // Create the list to return
            IList<T> posts = new List<T>(listSize);

            // The using block is used to call dispose automatically even if there are an exception.
            using (MySqlConnection cn = new MySqlConnection(this.options.connection_string))
            {
                // The using block is used to call dispose automatically even if there are an exception.
                using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                {
                    // Add parameters
                    foreach (KeyValuePair<string, object> entry in parameters)
                    {
                        cmd.Parameters.AddWithValue(entry.Key, entry.Value);
                    }

                    // Create a reader
                    MySqlDataReader reader = null;

                    // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                    // avoid having our application crash in such cases.
                    try
                    {
                        // Open the connection.
                        cn.Open();

                        // Fill the reader with data from the select command.
                        reader = cmd.ExecuteReader();

                        // Loop through the reader as long as there is something to read.
                        while (reader.Read())
                        {
                            posts.Add((T)Activator.CreateInstance(typeof(T), reader));
                        }

                    }
                    catch (MySqlException)
                    {
                        throw;
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                    finally
                    {
                        // Call dispose when done reading to avoid memory leakage
                        if (reader != null)
                            reader.Dispose();
                    }
                }
            }

            // Return the list of posts
            return posts;

        } // End of the GetModelList method

        /// <summary>
        /// Get a dictionary
        /// </summary>
        public IDictionary<TKey, TValue> GetKeyValueDictionary<TKey, TValue>(string sql, IDictionary<string, object> parameters, Int32 listSize)
        {
            // Create the dictionary to return
            IDictionary<TKey, TValue> posts = new Dictionary<TKey, TValue>(listSize);

            // The using block is used to call dispose automatically even if there are an exception
            using (MySqlConnection cn = new MySqlConnection(this.options.connection_string))
            {
                // The using block is used to call dispose automatically even if there is a exception
                using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                {
                    // Add parameters
                    foreach (KeyValuePair<string, object> entry in parameters)
                    {
                        cmd.Parameters.AddWithValue(entry.Key, entry.Value);
                    }

                    // Create a reader
                    MySqlDataReader reader = null;

                    // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                    // avoid having our application crash in such cases
                    try
                    {
                        // Open the connection.
                        cn.Open();

                        // Fill the reader with data from the select command
                        reader = cmd.ExecuteReader();

                        // Loop through the reader as long as there is something to read
                        while (reader.Read())
                        {
                            posts.Add((TKey)reader[0], (TValue)reader[1]);
                        }
                    }
                    catch (MySqlException)
                    {
                        throw;
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                    finally
                    {
                        // Dispose when done reading to avoid memory leakage
                        if (reader != null)
                            reader.Dispose();
                    }
                }
            }

            // Return the dictionary
            return posts;

        } // End of the GetKeyValueDictionary method

        #endregion

        #region Delete methods

        /// <summary>
        /// Delete posts
        /// </summary>
        public Int32 Delete(string sql, IDictionary<string, object> parameters)
        {
            // Create the integer to return
            Int32 errorNumber = 0;

            // The using block is used to call dispose automatically even if there is a exception.
            using (MySqlConnection cn = new MySqlConnection(this.options.connection_string))
            {
                // The using block is used to call dispose automatically even if there is a exception.
                using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                {
                    // Add parameters
                    foreach (KeyValuePair<string, object> entry in parameters)
                    {
                        cmd.Parameters.AddWithValue(entry.Key, entry.Value);
                    }

                    // The Try/Catch/Finally statement is used to handle unusual exceptions in the code to
                    // avoid having our application crash in such cases.
                    try
                    {
                        // Open the connection.
                        cn.Open();

                        // Execute the delete
                        cmd.ExecuteNonQuery();

                    }
                    catch (MySqlException sqlEx)
                    {
                        errorNumber = sqlEx.Number;
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }

            // Return the error number
            return errorNumber;

        } // End of the Delete method

        #endregion

    } // End of the class

} // End of the namespace