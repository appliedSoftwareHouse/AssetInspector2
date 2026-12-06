using System;
using System.Collections.Generic;
using System.Text;

namespace DB.Core.Migration.Process
{
    public class Migration_Locations
    {
        public DBContextClass? db { get; set; }
        public MigrationClient? Client { get; set; }
        public List<string> Logs { get; set; } = [];
        public Operation Operation { get; set; }

        public Migration_Locations(MigrationClient _Client, DBContextClass _db, Operation _Operation)
        {
            db = _db;
            Client = _Client;
            Operation = _Operation;
        }


        public async Task<bool> DoLocationMigration()
        {
            try
            {
                if (Client == null || db == null) return false;

                // 1) Create the SystemTransaction row — abort if it fails
                var txId = db.GetTransactionID("Create Locations by migration process.", 1);
                if ( txId == null)
                {
                    return false;
                }

                // 2) Fetch source data
                var response = await Client.GetLocations();
                if (!response.IsSuccess) return false;
                var locationList = response.ReturnedData ?? new List<LocationViewModel>();

                // 3) Insert Locations rows, all tagged with txId
                db.CommandClear();
                db.Command.CommandText = $@"
                        INSERT INTO [{db.DbName}].[dbo].[Locations]
                            (ID, Code, Title, TitleAr, ParentID, Image, RefID, RefCode,
                             IsActive, Nature, AddDate, TransactionID)
                        VALUES
                            (@ID, @Code, @Title, @TitleAr, @ParentID, @Image, @RefID, @RefCode,
                             @IsActive, @Nature, @AddDate, @TransactionID)";

                foreach (var loc in locationList)
                {
                    if (loc.LocationID <= 0) continue;
                    if (db.ID_IsExist("Locations", loc.LocationID)) continue;

                    // Truncate RefCode to fit nvarchar(50)
                    var refCode = loc.RefCode ?? loc.LocationRefID;
                    if (refCode != null && refCode.Length > 50)
                        refCode = refCode.Substring(0, 50);

                    db.Command.Parameters.Clear();
                    db.Command.Parameters.AddWithValue("@ID", loc.LocationID);
                    db.Command.Parameters.AddWithValue("@Code", (object?)loc.LocationCode ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@Title", (object?)loc.LocationNameEn ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@TitleAr", (object?)loc.LocationName ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@ParentID", (object?)loc.ParentLocationID ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@Image", DBNull.Value);
                    db.Command.Parameters.AddWithValue("@RefID", (object?)loc.RefID ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@RefCode", (object?)refCode ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@IsActive", true);
                    db.Command.Parameters.AddWithValue("@Nature", DBNull.Value);
                    db.Command.Parameters.AddWithValue("@AddDate", DateTime.Now);
                    db.Command.Parameters.AddWithValue("@TransactionID", txId);

                    db.Command.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception Error)
            {
                Operation.Error(Error,"Migration_Locations", "DoLocationMigration");
            }
            return false;
        }

        


    }
}
