using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Checkpoint_19_Database.Database
{
    public class DBManager
    {
        private string _connectionString;

        public DBManager(IConfiguration config)
        {
            // Grab the string once and store it as plain text
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public int ExecuteNonQuery(string query)
        {
            SqlConnection myConnection = new SqlConnection(_connectionString);
            try
            {
                myConnection.Open();
                SqlCommand myCommand = new SqlCommand(query, myConnection);
                return myCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("SQL Error: " + ex.Message);
                return 0;
            }
            finally
            {
                myConnection.Close();
            }
        }

        public DataTable ExecuteReader(string query)
        {
            SqlConnection myConnection = new SqlConnection(_connectionString);
            DataTable dt = new DataTable();
            try
            {
                myConnection.Open();
                SqlCommand myCommand = new SqlCommand(query, myConnection);
                SqlDataReader reader = myCommand.ExecuteReader();
                dt.Load(reader);
                reader.Close();
                return dt;
            }
            catch (Exception ex)
            {
                Console.WriteLine("SQL Error: " + ex.Message);
                return dt; // Returns an empty table instead of null so HTML loops don't crash
            }
            finally
            {
                myConnection.Close();
            }
        }

        public object ExecuteScalar(string query)
        {
            SqlConnection myConnection = new SqlConnection(_connectionString);
            try
            {
                myConnection.Open();
                SqlCommand myCommand = new SqlCommand(query, myConnection);
                return myCommand.ExecuteScalar();
            }
            catch (Exception ex)
            {
                Console.WriteLine("SQL Error: " + ex.Message);
                return 0;
            }
            finally
            {
                myConnection.Close();
            }
        }
    }
}