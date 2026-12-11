using System;
using System.Collections.Generic;
using System.Text;

namespace DB.Core.Migration.Process
{
    public class Migration_AssetClasses
    {
        public List<ClassViewModel> ClassList { get; set; }
        public DBContextClass? db { get; set; }
        public MigrationClient? Client { get; set; }
        public Operation Operation { get; set; }
        public List<string> Logs { get; set; } = [];


        public Migration_AssetClasses(MigrationClient _Client, DBContextClass _db, Operation _Operation)
        {
            Client = _Client;
            db = _db;
            Operation = _Operation;
            ClassList = [];
        }

        public async Task<bool> DoClassMigration()
        {
            try
            {
                if (Client == null || db == null) return false;

                var response = await Client.GetAssetClasses();
                if (!response.IsSuccess) return false;

                var classList = response.ReturnedData ?? new List<ClassViewModel>();

                var txId = db.GetTransactionID("Create asset classification by migration process",1);

                if (txId == null) { return false; }

                db.CommandClear();
                db.Command.CommandText = $@"
                                        INSERT INTO [{db.DbName}].[dbo].[AssetClasses]
                                            (ID, Code, Title, LangCode, ParentID, Image, RefID, Refcide,
                                             IsActive, AddDate, TransactionID)
                                        VALUES
                                            (@ID, @Code, @Title, @LangCode, @ParentID, @Image, @RefID, @RefCode,
                                             @IsActive, @AddDate, @TransactionID)";

                //db.Command.Connection.BeginTransaction();

                foreach (var ac in classList)
                {
                    if (ac.ClassID <= 0) continue;
                    if (db.ID_IsExist("AssetClasses", ac.ClassID)) continue;

                    db.Command.Parameters.Clear();

                    db.Command.Parameters.AddWithValue("@ID", ac.ClassID);
                    db.Command.Parameters.AddWithValue("@Code", (object?)ac.ClassCode ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@Title", (object?)ac.ClassNameEn ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@LangCode", "en");                 // see note
                    db.Command.Parameters.AddWithValue("@ParentID", (object?)ac.ClassParentID ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@Image", (object?)ac.ClassImageName ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@RefID", (object?)ac.ClassRefId ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@RefCode", (object?)ac.ClassRefCode ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@IsActive", true);
                    db.Command.Parameters.AddWithValue("@AddDate", DateTime.Now);
                    db.Command.Parameters.AddWithValue("@TransactionID", txId);

                    db.Command.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception Error)
            {
                Operation.Error(Error,"Migration_AssetClasses", "DoClassMigration");
            }
            return false;
        }

  
        


        
        
    }
}
