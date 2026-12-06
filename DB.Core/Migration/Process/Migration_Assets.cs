using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DB.Core.Migration.Process
{
    public class Migration_Assets
    {
        public List<AssetViewModel> AssetsList { get; set; }
        public DBContextClass? db { get; set; }
        public MigrationClient? Client { get; set; }
        public Operation Operation { get; set; }
        public List<string> Logs { get; set; } = [];

        public Migration_Assets(MigrationClient _Client, DBContextClass _db, Operation _Operation)
        {
            Client = _Client;
            db = _db;
            Operation = _Operation;
            AssetsList = [];
        }

        internal async Task<bool> DoAssetsMigration()
        {
            try
            {
                if (Client == null || db == null) return false;

                // 1) Create the SystemTransaction row — abort if it fails
                var txId = db.GetTransactionID("Create Assets by migration process.", 1);
                if (txId == null)
                {
                    return false;
                }

                // 2) Fetch source data (uses pre-loaded AssetsList if populated, otherwise fetches from Client)
                if (AssetsList == null || AssetsList.Count == 0)
                {
                    var response = await Client.GetAssetsAsync(); // Adjust method name if different on MigrationClient
                    if (!response.IsSuccess) return false;
                    AssetsList = response.ReturnedData ?? new List<AssetViewModel>();
                }

                // 3) Insert Assets rows, all tagged with txId
                db.CommandClear();
                db.Command.CommandText = $@"
                        INSERT INTO [{db.DbName}].[dbo].[Assets]
                            (ID, Code, Name, Photo, RegisteredDate, PurchasedDate, AssetGroup,
                             ClassID, LocationID, DepartmentID, AssetStatusID, AssetUnitID,
                             MaintenanceID, IsContainer, IsDepreciable, AddTrancaction,
                             UpdateTransaction, RefID, RefCode, Notes)
                        VALUES
                            (@ID, @Code, @Name, @Photo, @RegisteredDate, @PurchasedDate, @AssetGroup,
                             @ClassID, @LocationID, @DepartmentID, @AssetStatusID, @AssetUnitID,
                             @MaintenanceID, @IsContainer, @IsDepreciable, @AddTrancaction,
                             @UpdateTransaction, @RefID, @RefCode, @Notes)";

                foreach (var asset in AssetsList)
                {
                    if (asset.AssetID <= 0) continue;
                    if (db.ID_IsExist("Assets", asset.AssetID)) continue;

                    // Truncate nvarchar(50) fields to prevent SQL truncation errors
                    var code = asset.AssetCode.ToString();
                    if (code.Length > 50)
                        code = code.Substring(0, 50);

                    var assetGroup = asset.AssetGroupCode;
                    if (assetGroup != null && assetGroup.Length > 50)
                        assetGroup = assetGroup.Substring(0, 50);

                    var refCode = asset.RefCode ?? asset.ExternalReferenceID;
                    if (refCode != null && refCode.Length > 50)
                        refCode = refCode.Substring(0, 50);

                    db.Command.Parameters.Clear();
                    db.Command.Parameters.AddWithValue("@ID", asset.AssetID);
                    db.Command.Parameters.AddWithValue("@Code", code);
                    db.Command.Parameters.AddWithValue("@Name", (object?)asset.AssetName ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@Photo", (object?)asset.AssetPhoto ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@RegisteredDate", DateTime.Now);
                    db.Command.Parameters.AddWithValue("@PurchasedDate", (object?)asset.PurchasedDate ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@AssetGroup", (object?)assetGroup ?? DBNull.Value);
                    db.Command.Parameters.AddWithValue("@ClassID", asset.ClassID);
                    db.Command.Parameters.AddWithValue("@LocationID", asset.LocationID);
                    db.Command.Parameters.AddWithValue("@DepartmentID", DBNull.Value);
                    db.Command.Parameters.AddWithValue("@AssetStatusID", asset.AssetStateID);
                    db.Command.Parameters.AddWithValue("@AssetUnitID", asset.AssetUnitID);
                    db.Command.Parameters.AddWithValue("@MaintenanceID", DBNull.Value);
                    db.Command.Parameters.AddWithValue("@IsContainer", asset.IsContainer);
                    db.Command.Parameters.AddWithValue("@IsDepreciable", DBNull.Value);
                    db.Command.Parameters.AddWithValue("@AddTrancaction", txId); // Matches exact column spelling in DDL
                    db.Command.Parameters.AddWithValue("@UpdateTransaction", DBNull.Value);
                    db.Command.Parameters.AddWithValue("@RefID", GetRefID(asset.RefID!));
                    db.Command.Parameters.AddWithValue("@RefCode", GetRefCode(asset.RefCode!));
                    db.Command.Parameters.AddWithValue("@Notes", DBNull.Value);

                    db.Command.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception Error)
            {
                Operation.Error(Error, "Migration_Assets", "DoAssetsMigration");
            }
            return false;
        }

        private object GetRefID(object _refID)
        {
            if(_refID == null) { return DBNull.Value; }
            if((int)_refID == 0) { return DBNull.Value; }
            return _refID;
        }

        private object GetRefCode(object _refCode)
        {
            if (_refCode == null) { return DBNull.Value; }
            if (string.IsNullOrEmpty((string)_refCode)) { return DBNull.Value; }
            return _refCode;
        }
    }
}
