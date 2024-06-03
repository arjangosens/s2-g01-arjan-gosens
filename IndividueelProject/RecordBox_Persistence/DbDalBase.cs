using Microsoft.Data.SqlClient;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Persistence
{
    public abstract class DbDalBase : IDisposable
    {
        private readonly string _connectionString;
        protected SqlConnection connection;

        protected DbDalBase()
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
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            CloseConnection();
            connection.Dispose();
        }

        protected static DataResult<List<T>> GetListDataResult<T>(List<T> items)
        {
            DataResult<List<T>> result;
            if (items.Count > 0)
            {
                result = DataResult<List<T>>.SuccessResult(items);
            }
            else
            {
                result = DataResult<List<T>>.FailureResult(ErrorMessage.NotFound);
            }

            return result;
        }

        protected static DataResult<T> GetDataResult<T>(T item)
        {
            DataResult<T> result;
            if (item != null)
            {
                result = DataResult<T>.SuccessResult(item);
            }
            else
            {
                result = DataResult<T>.FailureResult(ErrorMessage.NotFound);
            }

            return result;
        }
    }
}