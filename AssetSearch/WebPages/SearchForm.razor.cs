using AssetSearch.SearchModels;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace AssetSearch.WebPages
{
    public partial class SearchForm
    {
        
        public SearchVM SearchViewModel { get; set; } = new();
        public SearchModel SearchModel { get; set; } = new();

        public bool ShowAssetClasses { get; set; }
        public bool ShowLocations { get; set; }
        public bool ShowDepartment { get; set; }
        public bool ShowAssetStatus { get; set; }

        // Titles shown on the picker buttons
        private string? SelectedClassTitle { get; set; }
        private string? SelectedLocationTitle { get; set; }
        private string? SelectedDepartmentTitle { get; set; }
        private string? SelectedStatusTitle { get; set; }
        private bool IsArabic => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";


        protected override void OnInitialized()
        {
            SetSidebar.Invoke(false);
            SearchModel = new SearchModel(dbContext);
        }



        private async Task HandleSearch()
        {
            SearchModel.SearchResults = await SearchModel.SearchAsync(SearchViewModel);
            await OnSearchCompleted.InvokeAsync(SearchModel);

        }

        private void ResetForm()
        {
            SearchViewModel = new SearchVM();
            SelectedClassTitle = null;
            SelectedLocationTitle = null;
            SelectedDepartmentTitle = null;
            SelectedStatusTitle = null;
            SearchModel.SearchResults = new();
        }

        #region Selection
        private async Task OnClassSelected(int? classId)
        {
            ShowAssetClasses = false;

            if (!classId.HasValue)
            {
                SearchViewModel.ClassID = null;
                SelectedClassTitle = string.Empty;
                return;
            }

            SearchViewModel.ClassID = classId.Value;

            // Direct DB lookup — no cache
            var assetClass = await dbContext.AssetClasses
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ID == classId.Value);

            SelectedClassTitle = SearchHelper.ResolveTitle(assetClass, IsArabic, classId.Value);
        }
        private async Task OnLocationSelected(int? locationId)
        {
            ShowLocations = false;

            if (!locationId.HasValue)
            {
                SearchViewModel.LocationID = null;
                SelectedLocationTitle = string.Empty;
            }

            SearchViewModel.LocationID = locationId!.Value;

            var assetLocation = dbContext.Locations
                .AsNoTracking()
                .FirstOrDefault(e => e.ID == locationId.Value);

            SelectedLocationTitle = SearchHelper.ResolveTitle(assetLocation, IsArabic, locationId.Value);

        }
        private void OnDepartmentSelected(int? departmentId)
        {
            ShowDepartment = false;
            if (!departmentId.HasValue)
            {
                SearchViewModel.DepartmentID = null;
                SelectedDepartmentTitle = string.Empty;
            }

            SearchViewModel.DepartmentID = departmentId.Value;

            var assetDepartment = dbContext.Departments
            .AsNoTracking()
            .FirstOrDefault(e => e.ID == departmentId.Value);

            SelectedDepartmentTitle = SearchHelper.ResolveTitle(assetDepartment, IsArabic, departmentId.Value);
        }
        private void OnAssetStatusSelected(HashSet<int> assetStatusIds)
        {
            ShowAssetStatus = false;

            if (assetStatusIds.Count > 0)
            {
                SearchViewModel.AssetStateIDs = assetStatusIds.ToList();
                SelectedStatusTitle = $"{assetStatusIds.Count} selected";
            }
            else
            {
                SearchViewModel.AssetStateIDs = null;
                SelectedStatusTitle = null;
            }
        }
        #endregion
    }
}

