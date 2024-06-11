using Microsoft.Data.SqlClient;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
namespace RecordBox_Persistence
{
    public abstract class DbDalBase : IDisposable
    {
        private readonly string _connectionString;
        protected SqlConnection connection;

        protected DbDalBase()
        {
            string? connectionString = Environment.GetEnvironmentVariable("RECORDBOX_DB") ?? "Password = 8zb6MbejAcQku3; Persist Security Info = True; User ID = dbi535145_recordbox; Initial Catalog = dbi535145_recordbox; Data Source = mssqlstud.fhict.local; TrustServerCertificate = True";
            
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
            if (!object.Equals(item, default(T)))
            {
                result = DataResult<T>.SuccessResult(item);
            }
            else
            {
                result = DataResult<T>.FailureResult(ErrorMessage.NotFound);
            }

            return result;
        }

        protected static void AddSqlParameterIfExists(SqlCommand command, string parameterName, object? value)
        {
            if (value != null && value.ToString() != "")
            {
                command.Parameters.Add(new SqlParameter(parameterName, value));
            }
        }
    }
}