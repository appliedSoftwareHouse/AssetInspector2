using AppModels.Login;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DB.Core
{
    public class DBContextClass
    {
        public readonly SqlConnection Connection;
        public SqlCommand Command;
        public string DbName { get; set; }
        public UserProfile UserProfile { get; set; }
        public Operation dbOperation { get; set; }


        #region Constructor
        public DBContextClass(string connectionString, string dbName, UserProfile _userProfile)
        {
            Connection = new SqlConnection(connectionString);
            Command = new("", Connection);
            DbName = dbName;
            UserProfile = _userProfile;
            dbOperation = new(Connection, DbName);
        }
        #endregion

        #region Error Handling
        public void Error(Exception ex, string source, string methodName, string appName = "Unknown", string appUser = "System")
        => dbOperation.Error(ex, source, methodName, appName, "System");

        public void Error(string message, string source, string methodName, string appName = "Unknown", string appUser = "System")
            => dbOperation.Error(message, source, methodName, appName, appUser);

        #endregion


        #region Connection Status checker
        public bool IsConnected => Is_Connected();
        private bool Is_Connected()
        {
            try
            {
                if (Connection.State != ConnectionState.Open) Connection.Open();
                return Connection.State == ConnectionState.Open;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region Initialize SQL command
        public void CommandClear()
        {
            Command = new("", Connection);
            Command.Parameters.Clear();
        }

        public void CommandClear(SqlTransaction transaction)
        {
            Command = new("", Connection, transaction);
            Command.Parameters.Clear();
        }
        #endregion

        public bool ID_IsExist(string dataTable, int? id)
        {
            if (id == null) return false;

            using var sqlCommand = new SqlCommand
            {
                Connection = Connection,
                CommandType = CommandType.Text,
                CommandText = "SELECT ID FROM [" + DbName + "].[dbo].[" + dataTable + "] WHERE ID = @ID"
            };
            sqlCommand.Parameters.AddWithValue("@ID", id);

            var result = sqlCommand.ExecuteScalar();
            if (result == null || result == DBNull.Value) return false;
            return Convert.ToInt32(result) == id;
        }

        /// <summary>Records a system transaction attributed to the current user.</summary>
        public async Task<Guid?> GetTransactionIDAsync(string traxText, int traxType)
        {
            return CreateSystemTransaction(out var trxId, traxText, traxType)
                ? trxId
                : null;
        }

        /// <summary>Legacy sync overload — always attributes to System. Prefer the async version.</summary>
        [Obsolete("Use GetTransactionIDAsync so the transaction is attributed to the current user.")]
        public Guid? GetTransactionID(string traxText, int traxType)
        {
            return CreateSystemTransaction(out var trxId, traxText, traxType)
                ? trxId
                : null;
        }

        private bool CreateSystemTransaction(out Guid transactionId, string transactionName, int transactionType)
        {
            transactionId = Guid.NewGuid();

            CommandClear();
            Command.CommandText = $@"
                INSERT INTO [{DbName}].[dbo].[SystemTransaction]
                    (TransactionID, TransactionName, TransactionDate, TransactionByUserID, TransactionType)
                VALUES
                    (@TransactionID, @TransactionName, @TransactionDate, @TransactionByUserID, @TransactionType)";

            Command.Parameters.AddWithValue("@TransactionID", transactionId);
            Command.Parameters.AddWithValue("@TransactionName", transactionName);
            Command.Parameters.AddWithValue("@TransactionDate", DateTime.Now);
            Command.Parameters.AddWithValue("@TransactionByUserID", UserProfile.UserID);
            Command.Parameters.AddWithValue("@TransactionType", transactionType);

            return Command.ExecuteNonQuery() == 1;
        }
    }
}