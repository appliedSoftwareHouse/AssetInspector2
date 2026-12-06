using Microsoft.Data.SqlClient;
using System.Data;

namespace DB.Core
{
    public class Operation
    {
        public DBContextClass db { get; set; }



        public Operation(DBContextClass _db)
        {
            db = _db;
        }

        public void Error(string message, string source, string methodName,
                  string appName = "Unknown", string appUser = "System")
        {
            using (var cmd = new SqlCommand(
                        @"INSERT INTO [dbo].[ErrorLogs]
                      ([ErrorDateTime], [Message], [StackTrace], [InnerException],[ExceptionType], [Source], [MethodName], [AppName], [AppUser])
                        VALUES (@ErrorDateTime, @Message, NULL, NULL, NULL, @Source, @MethodName, @AppName, @AppUser)",
                        db.Connection))
            {
                cmd.Parameters.Add("@ErrorDateTime", SqlDbType.DateTime2).Value = DateTime.UtcNow;
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, -1).Value = message ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Source", SqlDbType.NVarChar, 50).Value = (object)source ?? DBNull.Value;
                cmd.Parameters.Add("@MethodName", SqlDbType.NVarChar, 50).Value = (object)methodName ?? DBNull.Value;
                cmd.Parameters.Add("@AppName", SqlDbType.NVarChar, 50).Value = appName;
                cmd.Parameters.Add("@AppUser", SqlDbType.NVarChar, 50).Value = appUser;

                cmd.ExecuteNonQuery();
            }
        }

        public void Error(Exception ex, string source, string methodName,
                  string appName = "Unknown", string appUser = "System")
        {
            if (ex == null || db?.Connection == null) return;

            using (var cmd = new SqlCommand(
                $@"INSERT INTO [{db.DbName}].[dbo].[ErrorLogs]
                ([ErrorDateTime], [Message], [StackTrace], [InnerException],
                [ExceptionType], [Source], [MethodName], [AppName], [AppUser])
                VALUES (@ErrorDateTime, @Message, @StackTrace, @InnerException,
                @ExceptionType, @Source, @MethodName, @AppName, @AppUser)",
                db.Connection))
            {
                cmd.Parameters.Add("@ErrorDateTime", SqlDbType.DateTime2).Value = DateTime.UtcNow;
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, -1).Value = (object)ex.Message ?? DBNull.Value;
                cmd.Parameters.Add("@StackTrace", SqlDbType.NVarChar, -1).Value = (object)ex.StackTrace ?? DBNull.Value;
                cmd.Parameters.Add("@InnerException", SqlDbType.NVarChar, -1).Value = (object)ex.InnerException?.ToString() ?? DBNull.Value;
                cmd.Parameters.Add("@ExceptionType", SqlDbType.NVarChar, 200).Value = (object)ex.GetType().FullName ?? DBNull.Value;
                cmd.Parameters.Add("@Source", SqlDbType.NVarChar, 50).Value = (object)source ?? DBNull.Value;
                cmd.Parameters.Add("@MethodName", SqlDbType.NVarChar, 50).Value = (object)methodName ?? DBNull.Value;
                cmd.Parameters.Add("@AppName", SqlDbType.NVarChar, 50).Value = (object)appName ?? DBNull.Value;
                cmd.Parameters.Add("@AppUser", SqlDbType.NVarChar, 50).Value = (object)appUser ?? DBNull.Value;

                cmd.ExecuteNonQuery();
            }
        }

    }
}