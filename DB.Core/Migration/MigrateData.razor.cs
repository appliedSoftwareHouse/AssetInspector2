
using DB.Core.Migration.Process;

namespace DB.Core.Migration
{
    public partial class MigrateData
    {
        public bool IsLoading { get; set; } = true;
        private bool IsBusy;
        private string CurrentStep = "";
        private readonly List<(string Text, bool IsError)> Messages = new();

        public MigrationClient Migration { get; set; } = new();
        public Migration_AssetClasses? AssetClassesMigration { get; set; }
        public Migration_Locations? LocationsMigration { get; set; }
        public Migration_Assets? AssetsMigration { get; set; }

        protected override async Task OnInitializedAsync()
        {
            //AssetClassesMigration = new(Migration, db, Operation);
            //LocationsMigration = new(Migration, db, Operation);
            //AssetsMigration = new(Migration, db, Operation);

            IsLoading = false;
        }

        #region Start All Steps of Migration processes.
        private async Task MigrateStart()
        {
            Messages.Clear();

            
            
            

            await MigrateAssetClasses();
            await Migratelocations();
            await MigrateAssets();
        }
        #endregion

        #region Migration Steps 
        private async Task MigrateAssetClasses()
        {
            await RunStep("Asset Classes", async () =>
            {
                AssetClassesMigration = new(Migration, db, Operation);
                var ok = await AssetClassesMigration.DoClassMigration();
                if (!ok)
                {
                    Operation.Error(new Exception("DoClassMigration returned false."), "MigrateData", "MigrateAssetClasses");
                }

                Messages.Add(("Asset Classes have been migrated.", false));
            });
        }
        private async Task Migratelocations()
        {
            await RunStep("Locations", async () =>
            {
                LocationsMigration = new(Migration, db, Operation);
                try
                {
                    var ok = await LocationsMigration.DoLocationMigration();
                    if (!ok)
                    {
                        Operation.Error(new Exception("DoLocationMigration returned false."), "MigrateData", "Migratelocations");
                    }

                    Messages.Add(("Locations have been migrated.", false));
                }
                catch (Exception)
                {
                    Operation.Error(new Exception("DoLocationMigration failed."), "MigrateData", "Migratelocations");
                    
                }
                finally
                {
                    LocationsMigration = null;   // optional: makes a later use fail fast
                }

            });
        }
        private async Task MigrateAssets()
        {
            await RunStep("Assets", async () =>
            {
                AssetsMigration = new(Migration, db, Operation);
                try
                {
                    var ok = await AssetsMigration.DoAssetsMigration();
                    if (!ok)
                    {
                        Operation.Error(new Exception("DoAssetsMigration returned false."), "MigrateData", "MigrateAssets");
                    }

                    Messages.Add(("Assets have been migrated.", false));
                }
                catch (Exception)
                {
                   
                    Operation.Error(new Exception("DoAssetsMigration failed."), "MigrateData", "MigrateAssets");
                }
                finally
                {
                    AssetsMigration = null;   // optional: makes a later use fail fast
                }
            });
        }
        #endregion

        #region Helper Methods that display the message of step on UI
        private async Task RunStep(string stepName, Func<Task> work)
        {
            if (IsBusy) return;

            IsBusy = true;
            CurrentStep = $"Migrating {stepName}...";
            StateHasChanged();                       

            try
            {
                await Task.Yield();
                await work();
            }
            catch (Exception ex)
            {
                Messages.Add(($"{stepName} migration failed: {ex.Message}", true));
            }
            finally
            {
                IsBusy = false;
                CurrentStep = "";
                StateHasChanged();                   // hide overlay, refresh UI
            }
        }
        #endregion
    }
}
