using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Persistence.DBRepositories
{
    public abstract class DBRepositoryBase
    {
        private readonly string _connectionString;
        protected SqlConnection connection;

        protected DBRepositoryBase()
        {
            string? connectionString = Environment.GetEnvironmentVariable("RECORDBOX_DB");
            if (!string.IsNullOrEmpty(connectionString))
            {
                _connectionString = connectionString;
            }
            else
            {
                throw new InvalidOperationException("Database connection string is not set in the environment variable.");
            }
            connection = new SqlConnection(_connectionString);
        }

        protected void OpenConnection()
        {
            if (connection == null)
            {
                connection = new SqlConnection(_connectionString);
            }

            if (connection.State != System.Data.ConnectionState.Open)
            {
                connection.Open();
            }
        }

        protected void CloseConnection()
        {
            if (connection != null && connection.State != System.Data.ConnectionState.Closed)
            {
                connection.Close();
            }
        }

        public void Dispose()
        {
            CloseConnection();
            connection.Dispose();
        }

    }
}
