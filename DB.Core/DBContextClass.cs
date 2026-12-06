using AppConfig;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Xml.Linq;

namespace DB.Core
{
    public class DBContextClass
    {
        public readonly SqlConnection Connection;
        public SqlCommand Command;
        public ConfigModel? Config { get; set; }
        public string DbName { get; set; }
        public string UserName { get; set; }
        
      


        #region Constructor
        public DBContextClass(string _ConnectionString, string _dbName)
        {
            Connection = new(_ConnectionString);
            Command = new("", Connection);
            DbName = _dbName;
            UserName = "System";
        }
        #endregion


        #region Connection Status cheaker
        public bool IsConnected => Is_Connected();
        private bool Is_Connected()
        {
            try
            {
                if (Connection.State != ConnectionState.Open) { Connection.Open(); }
                return Connection.State == ConnectionState.Open;
            }
            catch
            {
                return false;
            }
        }
        #endregion


        #region Initilize SQL command
        public void CommandClear()
        {
            Command = new("", Connection);
            Command.Parameters.Clear();
        }

        public void CommandClear(SqlTransaction _tranaction)
        {
            Command = new("", Connection, _tranaction);
            Command.Parameters.Clear();
        }
        #endregion

        public bool ID_IsExist(string _DataTable, int? _ID)
        {
            if (_ID == null) return false;

            using SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = Connection;
            sqlCommand.CommandType = CommandType.Text;
            sqlCommand.CommandText = "SELECT ID FROM [" + DbName + "].[dbo].[" + _DataTable + "] WHERE ID = @ID";
            sqlCommand.Parameters.AddWithValue("@ID", _ID);
            object result = sqlCommand.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                return false;

            return Convert.ToInt32(result) == _ID;
        }


        public Guid? GetTransactionID(string TraxText, int TraxType)
        {
            if (!CreateSystemTransaction(out var trxId, TraxText, 1, TraxType))
            {
                return null;
            }

            return trxId;
        }
        private bool CreateSystemTransaction(
                    out Guid transactionId,
                    string transactionName,
                    int transactionByUserId,
                    int transactionType)
        {
            transactionId = Guid.NewGuid();

            
            // 1) Clear FIRST, then set text, then add params — in this order
            CommandClear();
            Command.CommandText = $@"
                INSERT INTO [{DbName}].[dbo].[SystemTransaction]
                    (TransactionID, TransactionName, TransactionDate, TransactionByUserID, TransactionType)
                VALUES
                    (@TransactionID, @TransactionName, @TransactionDate, @TransactionByUserID, @TransactionType)";

            Command.Parameters.Clear();
            Command.Parameters.AddWithValue("@TransactionID", transactionId);
            Command.Parameters.AddWithValue("@TransactionName", transactionName);
            Command.Parameters.AddWithValue("@TransactionDate", DateTime.Now);
            Command.Parameters.AddWithValue("@TransactionByUserID", transactionByUserId);
            Command.Parameters.AddWithValue("@TransactionType", transactionType);

            var rows = Command.ExecuteNonQuery();
            return rows == 1;
        }


    }
}
