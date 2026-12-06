
using DB.Core;
using DB.Core.Migration;
using DB.Core.Migration.Process;

namespace Db.Core.Migration
{
    public class MigrationService
    {
        public DBContextClass db { get; set; }
        public List<string> Logs { get; set; } = [];
        public MigrationClient Client { get; set; }
        public Operation Operation { get; set; }

        public MigrationService(MigrationClient _Client, DBContextClass _db, Operation _operation)
        {
            db = _db;   
            Client = _Client;
            Operation = _operation;

        }


        private void AddLog(string message)
        {
            Logs.Add($"{DateTime.Now:dd-MM-yyyy HH:mm:ss} - {message}");
        }

        //internal async Task<bool> DoClassMigration()
        //{
        //    Migration_AssetClasses assetClassesMigration = new Migration_AssetClasses(Client, db, Operation);
        //    var IsClassMigrate = await assetClassesMigration.DoClassMigration();
        //    Logs.AddRange(assetClassesMigration.Logs);
        //    AddLog("Migration completed.");
        //    return true;
        //}

        //internal async Task<bool> DoLocationMigration()
        //{
        //    Migration_Locations assetClassesMigration = new Migration_Locations(Client, db, Operation);
        //    var IsClassMigrate = await assetClassesMigration.DoLocationMigration();
        //    Logs.AddRange(assetClassesMigration.Logs);
        //    AddLog("Migration completed.");
        //    return true;
        //}

        //internal async Task<bool> DoAssetsMigration()
        //{
        //    Migration_Assets assetClassesMigration = new Migration_Assets(Client, db);
        //    var IsAssetsMigrate = await assetClassesMigration.DoAssetMigration();
        //    Logs.AddRange(assetClassesMigration.Logs);
        //    AddLog("Migration completed.");
        //    return true;
        //}
    }
}
