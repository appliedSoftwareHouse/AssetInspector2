
namespace DB.Core.Migration
{
    public partial class MigrateData
    {
        public MigrationClass Migration { get; set; } = new();
        public List<AssetViewModel> Data { get; set; } = [];
        public bool IsLoading { get; set; } = true;

        protected override async Task  OnInitializedAsync()
        {
            var _Response = await Migration.GetAllAssetsAsync();
            if(_Response.IsSuccess)
            {
                IsLoading = false;
                if(_Response.ReturnedData?.Count > 0)
                {
                    Data = _Response.ReturnedData!;
                }
            }
        }
    }
}
