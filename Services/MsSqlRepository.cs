using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Threading;
using Microsoft.Extensions.Options;
using Annytab.Options;

namespace Annytab.Repositories
{
    /// <summary>
    /// This class represent a database repository for a Microsoft Sql database
    /// </summary>
    public class MsSqlRepository : IDatabaseRepository
    {
        #region Variables

        private readonly DatabaseOptions options;

        #endregion

        #region Constructors

        /// <summary>
        /// Create a new sql repository
        /// </summary>
        /// <param name="options">Database options</param>
        public MsSqlRepository(IOptions<DatabaseOptions> options)
        {
            // Set values for instance variables
            this.options = options.Value;

        } // End of the constructor

        #endregion

        #region Insert methods

        /// <summary>
        /// Insert a post to the database
        /// </summary>
        /// <param name="sql">A sql statement with a INSERT command</param>
        /// <param name="parameters">A dictionary with parameters that are included in the sql statement</param>
        /// <param name="value">Returns a value from the sql query, can be a identity number or another value</param>
        /// <returns>Returns a value from the sql query, can be a identity number or another value</returns>
        public void Insert<T>(string sql, IDictionary<string, object> parameters, out T value)
        {
            // Create the variable to return
            value = default(T);

            // Make retries
            for (int r = 0; r < this.options.sql_retry_count; r++)
            {
                // The using block is used to call dispose automatically, even if there is a exception
                using (SqlConnection cn = new SqlConnection(this.options.connection_string))
                {
                    // The using block is used to call dispose automatically, even if there is a exception
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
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
                        catch (SqlException sqlEx)
                        {
                            // Sleep times should be random
                            Random rnd = new Random();

                            // Deadlock or timeout, 1205 = Deadlock, -2 = TimeOut
                            if (sqlEx.Number == 1205 || sqlEx.Number == -2)
                            {
                                Thread.Sleep(rnd.Next(5000, 10000));
                                continue;
                            }
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                }

                // No exceptions (break out from the loop)
                break;

            } // End of the for (int r = 0; r < sqlRetryCount; r++)

        } // End of the Insert method

        /// <summary>
        /// Insert a post to the database
        /// </summary>
        /// <param name="sql">A sql statement with a INSERT command</param>
        /// <param name="parameters">A dictionary with parameters that are included in the sql statement</param>
        public void Insert(string sql, IDictionary<string, object> parameters)
        {
            // Make retries
            for (int r = 0; r < this.options.sql_retry_count; r++)
            {
                // The using block is used to call dispose automatically even if there is a exception.
                using (SqlConnection cn = new SqlConnection(this.options.connection_string))
                {
                    // The Using block is used to call dispose automatically even if there is a exception.
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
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
                        catch (SqlException sqlEx)
                        {
                            // Sleep times should be random
                            Random rnd = new Random();

                            // Deadlock or timeout, 1205 = Deadlock, -2 = TimeOut
                            if (sqlEx.Number == 1205 || sqlEx.Number == -2)
                            {
                                Thread.Sleep(rnd.Next(5000, 10000));
                                continue;
                            }
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                }

                // No exceptions (break out from the loop)
                break;

            } // End of the for (int r = 0; r < sqlRetryCount; r++)

        } // End of the Insert method

        #endregion

        #region Update methods

        /// <summary>
        /// Update a post in the database
        /// </summary>
        /// <param name="sql">A sql statement with a UPDATE command</param>
        /// <param name="parameters">A dictionary with parameters that are included in the sql statement</param>
        public void Update(string sql, IDictionary<string, object> parameters)
        {
            // Make retries
            for (int r = 0; r < this.options.sql_retry_count; r++)
            {
                // The using block is used to call dispose automatically even if there is a exception.
                using (SqlConnection cn = new SqlConnection(this.options.connection_string))
                {
                    // The Using block is used to call dispose automatically even if there is a exception.
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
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
                        catch (SqlException sqlEx)
                        {
                            // Sleep times should be random
                            Random rnd = new Random();

                            // Deadlock or timeout, 1205 = Deadlock, -2 = TimeOut
                            if (sqlEx.Number == 1205 || sqlEx.Number == -2)
                            {
                                Thread.Sleep(rnd.Next(5000, 10000));
                                continue;
                            }
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                }

                // No exceptions (break out from the loop)
                break;

            } // End of the for (int r = 0; r < sqlRetryCount; r++)

        } // End of the Update method

        #endregion

        #region Count methods

        /// <summary>
        /// Count the number of posts
        /// </summary>
        /// <param name="sql">A sql statement with a SELECT command that returns a count</param>
        /// <param name="parameters">A dictionary with parameters that are included in the sql statement</param>
        /// <returns>The number of posts as the type(T) specified</returns>
        public T GetCount<T>(string sql, IDictionary<string, object> parameters)
        {
            // Create the variable to return
            T count = default(T);

            // Make retries
            for (int r = 0; r < this.options.sql_retry_count; r++)
            {
                // The using block is used to call dispose automatically even if there are an exception.
                using (SqlConnection cn = new SqlConnection(this.options.connection_string))
                {
                    // The using block is used to call dispose automatically even if there are an exception.
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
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
                            count = (T)cmd.ExecuteScalar();

                        }
                        catch (SqlException sqlEx)
                        {
                            // Sleep times should be random
                            Random rnd = new Random();

                            // Deadlock or timeout, 1205 = Deadlock, -2 = TimeOut
                            if (sqlEx.Number == 1205 || sqlEx.Number == -2)
                            {
                                Thread.Sleep(rnd.Next(5000, 10000));
                                continue;
                            }
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                }

                // No exceptions (break out from the loop)
                break;

            } // End of the for (int r = 0; r < sqlRetryCount; r++)

            // Return the count
            return count;

        } // End of the GetCount method

        #endregion

        #region Get methods

        /// <summary>
        /// Get a value as the type specified
        /// </summary>
        /// <param name="sql">A sql statement with a SELECT command that returns one value</param>
        /// <param name="parameters">A dictionary with parameters that are included in the sql statement</param>
        /// <returns>A value as the type specified</returns>
        public T GetValue<T>(string sql, IDictionary<string, object> parameters)
        {
            // Create the value to return
            T value = default(T);

            // Make retries
            for (int r = 0; r < this.options.sql_retry_count; r++)
            {
                // The using block is used to call dispose automatically even if there is a exception.
                using (SqlConnection cn = new SqlConnection(this.options.connection_string))
                {
                    // The using block is used to call dispose automatically even if there is a exception.
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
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
                        catch (SqlException sqlEx)
                        {
                            // Sleep times should be random
                            Random rnd = new Random();

                            // Deadlock or timeout, 1205 = Deadlock, -2 = TimeOut
                            if (sqlEx.Number == 1205 || sqlEx.Number == -2)
                            {
                                Thread.Sleep(rnd.Next(5000, 10000));
                                continue;
                            }
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                }

                // No exceptions (break out from the loop)
                break;

            } // End of the for (int r = 0; r < sqlRetryCount; r++)

            // Return the value
            return value;

        } // End of the GetValue method

        /// <summary>
        /// Get a model as the type specfied
        /// </summary>
        /// <param name="sql">A sql statement with a SELECT command that returns one post</param>
        /// <param name="parameters">A dictionary with parameters that are included in the sql statement</param>
        /// <returns>A model as the type (T) specified, null if nothing is found</returns>
        public T GetModel<T>(string sql, IDictionary<string, object> parameters)
        {
            // Create the post to return
            T post = default(T);

            // Make retries
            for (int r = 0; r < this.options.sql_retry_count; r++)
            {
                // The using block is used to call dispose automatically even if there are an exception.
                using (SqlConnection cn = new SqlConnection(this.options.connection_string))
                {
                    // The using block is used to call dispose automatically even if there are an exception.
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        // Add parameters
                        foreach (KeyValuePair<string, object> entry in parameters)
                        {
                            cmd.Parameters.AddWithValue(entry.Key, entry.Value);
                        }

                        // Create a SqlDataReader
                        SqlDataReader reader = null;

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
                        catch (SqlException sqlEx)
                        {
                            // Sleep times should be random
                            Random rnd = new Random();

                            // Deadlock or timeout, 1205 = Deadlock, -2 = TimeOut
                            if (sqlEx.Number == 1205 || sqlEx.Number == -2)
                            {
                                Thread.Sleep(rnd.Next(5000, 10000));
                                continue;
                            }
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

                // No exceptions (break out from the loop)
                break;

            } // End of the for (int r = 0; r < sqlRetryCount; r++)

            // Return the post
            return post;

        } // End of the GetModel method

        /// <summary>
        /// Get a list with models
        /// </summary>
        /// <param name="sql">A sql statement with a SELECT command that returns one or many posts</param>
        /// <param name="parameters">A dictionary with parameters that are included in the sql statement</param>
        /// <param name="listSize">The expected number of models in the list</param>
        /// <returns>A list with models as the type (T) specified</returns>
        public IList<T> GetModelList<T>(string sql, IDictionary<string, object> parameters, Int32 listSize)
        {
            // Create the list to return
            IList<T> posts = new List<T>(listSize);

            // Make retries
            for (int r = 0; r < this.options.sql_retry_count; r++)
            {
                // The using block is used to call dispose automatically even if there are an exception.
                using (SqlConnection cn = new SqlConnection(this.options.connection_string))
                {
                    // The using block is used to call dispose automatically even if there are an exception.
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        // Add parameters
                        foreach (KeyValuePair<string, object> entry in parameters)
                        {
                            cmd.Parameters.AddWithValue(entry.Key, entry.Value);
                        }

                        // Create a reader
                        SqlDataReader reader = null;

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
                        catch (SqlException sqlEx)
                        {
                            // Sleep times should be random
                            Random rnd = new Random();

                            // Deadlock or timeout, 1205 = Deadlock, -2 = TimeOut
                            if (sqlEx.Number == 1205 || sqlEx.Number == -2)
                            {
                                Thread.Sleep(rnd.Next(5000, 10000));
                                continue;
                            }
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

                // No exceptions (break out from the loop)
                break;

            } // End of the for (int r = 0; r < numberOfRetries; r++)

            // Return the list of posts
            return posts;

        } // End of the GetModelList method

        /// <summary>
        /// Get a dictionary
        /// </summary>
        /// <param name="sql">The select query must return two values, the first is the key and the second is the value</param>
        /// <param name="parameters">A dictionary with parameters that are included in the sql statement</param>
        /// <param name="listSize">The expected number of entries in the dictionary</param>
        /// <returns>A dictionary with keys and values</returns>
        public IDictionary<TKey, TValue> GetKeyValueDictionary<TKey, TValue>(string sql, IDictionary<string, object> parameters, Int32 listSize)
        {
            // Create the dictionary to return
            IDictionary<TKey, TValue> posts = new Dictionary<TKey, TValue>(listSize);

            // Make retries
            for (int r = 0; r < this.options.sql_retry_count; r++)
            {
                // The using block is used to call dispose automatically even if there are an exception
                using (SqlConnection cn = new SqlConnection(this.options.connection_string))
                {
                    // The using block is used to call dispose automatically even if there is a exception
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        // Add parameters
                        foreach (KeyValuePair<string, object> entry in parameters)
                        {
                            cmd.Parameters.AddWithValue(entry.Key, entry.Value);
                        }

                        // Create a reader
                        SqlDataReader reader = null;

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
                        catch (SqlException sqlEx)
                        {
                            // Sleep times should be random
                            Random rnd = new Random();

                            // Deadlock or timeout, 1205 = Deadlock, -2 = TimeOut
                            if (sqlEx.Number == 1205 || sqlEx.Number == -2)
                            {
                                Thread.Sleep(rnd.Next(5000, 10000));
                                continue;
                            }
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

                // No exceptions (break out from the loop)
                break;

            } // End of the for (int r = 0; r < numberOfRetries; r++)

            // Return the dictionary
            return posts;

        } // End of the GetKeyValueDictionary method

        #endregion

        #region Delete methods

        /// <summary>
        /// Delete posts
        /// </summary>
        /// <param name="sql">A sql statement with a DELETE command</param>
        /// <param name="parameters">A dictionary with parameters that are included in the sql statement</param>
        /// <returns>A number that indicates the type of sql error, 0 if no errors occured</returns>
        public Int32 Delete(string sql, IDictionary<string, object> parameters)
        {
            // Create the integer to return
            Int32 errorNumber = 0;

            // Make retries
            for (int r = 0; r < this.options.sql_retry_count; r++)
            {
                // The using block is used to call dispose automatically even if there is a exception.
                using (SqlConnection cn = new SqlConnection(this.options.connection_string))
                {
                    // The using block is used to call dispose automatically even if there is a exception.
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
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
                        catch (SqlException sqlEx)
                        {
                            // Sleep times should be random
                            Random rnd = new Random();

                            // Deadlock or timeout, 1205 = Deadlock, -2 = TimeOut
                            if (sqlEx.Number == 1205 || sqlEx.Number == -2)
                            {
                                Thread.Sleep(rnd.Next(5000, 10000));
                                continue;
                            }
                            else
                            {
                                errorNumber = sqlEx.Number;
                            }
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                }

                // No exceptions (break out from the loop)
                break;

            } // End of the for (int r = 0; r < sqlRetryCount; r++)

            // Return the error number
            return errorNumber;

        } // End of the Delete method

        #endregion

    } // End of the class

} // End of the namespace