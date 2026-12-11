using DB.EF.Data;
using DB.EF.Models;
using Microsoft.EntityFrameworkCore;
using static AppModels.AssetModels;

namespace AssetSearch.SearchModels
{
    public class SearchModel
    {
        public DBContext? dbContext { get; set; }
        public SearchVM ViewModel { get; set; }
        public List<Asset> SearchResults { get; set; } = [];
        public List<AssetViewModel> SearchViewResults { get; set; }
        public List<Asset> SelectedAssets { get; set; } = [];
        public List<int> SelectedAssetsIds { get; set; } = [];

        public Asset CurrentAsset { get; set; } = new();
        public List<string> Logs { get; set; } = new();

        #region Constructor
        public SearchModel()
        {
            dbContext = null;
            ViewModel = new();
        }

        public SearchModel(DBContext _dbContext)
        {
            dbContext = _dbContext;
            ViewModel = new();
        }

        public SearchModel(DBContext _dbContext, SearchVM _ViewModel)
        {
            dbContext = _dbContext;
            ViewModel = _ViewModel;
        }
        #endregion

        #region Query Builder
        public IQueryable<Asset> BuildQuery(SearchVM criteria)
        {
            if(dbContext == null)  return Enumerable.Empty<Asset>().AsQueryable();


            var q = dbContext?.Assets.AsQueryable() ?? Enumerable.Empty<Asset>().AsQueryable();

            if (criteria.ID.HasValue)
                q = q.Where(a => a.ID == criteria.ID.Value);

            if (!string.IsNullOrWhiteSpace(criteria.AssetCode))
                q = q.Where(a => a.Code != null && a.Code.Contains(criteria.AssetCode));

            if (!string.IsNullOrWhiteSpace(criteria.Name))
                q = q.Where(a => a.Name != null && a.Name.Contains(criteria.Name));

            if (criteria.RegisteredDate1.HasValue)
                q = q.Where(a => a.RegisteredDate >= criteria.RegisteredDate1.Value);

            if (criteria.RegisteredDate2.HasValue)
                q = q.Where(a => a.RegisteredDate <= criteria.RegisteredDate2.Value);

            if (criteria.PurchasedDate1.HasValue)
                q = q.Where(a => a.PurchasedDate >= criteria.PurchasedDate1.Value);

            if (criteria.PurchasedDate2.HasValue)
                q = q.Where(a => a.PurchasedDate <= criteria.PurchasedDate2.Value);

            if (criteria.AddDate1.HasValue)
            {
                var from = criteria.AddDate1.Value.Date;
                q = q.Where(a => a.AddTrancactionNavigation != null &&
                                 a.AddTrancactionNavigation.TransactionDate >= from);
            }

            if (criteria.AddDate2.HasValue)
            {
                var toExclusive = criteria.AddDate2.Value.Date.AddDays(1);
                q = q.Where(a => a.AddTrancactionNavigation != null &&
                                 a.AddTrancactionNavigation.TransactionDate < toExclusive);
            }

            if (criteria.ClassID.HasValue)
                q = q.Where(a => a.ClassID == criteria.ClassID.Value);

            if (criteria.LocationID.HasValue)
                q = q.Where(a => a.LocationID == criteria.LocationID.Value);

            if (criteria.DepartmentID.HasValue)
                q = q.Where(a => a.DepartmentID == criteria.DepartmentID.Value);

            if (criteria.AssetStateIDs != null && criteria.AssetStateIDs.Count > 0)
            {
                var ids = criteria.AssetStateIDs;
                q = q.Where(a => a.AssetStatusID != null && ids.Contains(a.AssetStatusID.Value)); // Note: your entity uses AssetStatusID
            }

            if (criteria.RefID.HasValue)
                q = q.Where(a => a.RefID == criteria.RefID.Value);

            if (!string.IsNullOrWhiteSpace(criteria.RefCode))
                q = q.Where(a => a.RefCode != null && a.RefCode.Contains(criteria.RefCode));

            return q;
        }
        #endregion

        #region Searching
        public async Task SearchAsync()
        {
            SearchResults = await BuildQuery(ViewModel).OrderByDescending(a => a.ID).ToListAsync();
        }

        public async Task<List<Asset>> SearchAsync(SearchVM criteria)
        {
            ViewModel = criteria;
            SearchResults = await BuildQuery(ViewModel).OrderByDescending(a => a.ID).ToListAsync();
            return SearchResults;
        }
        #endregion

        public async Task<List<AssetViewModel>?> GetAssetsVM()
        {
            if(SearchResults.Count > 0)
            {

                SearchResults.ForEach(e => SearchViewResults.Add(e.ToViewModel()));
                return SearchViewResults;
            }
            return null;
        }

        public async Task<Asset?> GetAssetByIdAsync(int id)
        {
            var _result = new Asset();
            if (dbContext == null) return null;
            if(SearchResults != null || !SearchResults!.Any())
            {
                _result = SearchResults!.FirstOrDefault(a => a.ID == id) ?? new();
            }
            return _result;
        }

        public async Task AddAssetInList(int _id)
        {
            if(_id > 0)
            {
                
                var _Asset = SearchResults.FirstOrDefault(e=> e.ID == _id);
                if(_Asset != null)
                {
                    SelectedAssets.Add(_Asset);
                    await GetAssetIds();
                }
            }
        }

        private async Task GetAssetIds()
        {
            SelectedAssetsIds = [..SelectedAssets.Select(a => a.ID)];
        }
    }
}