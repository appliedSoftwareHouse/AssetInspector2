
using DB.EF.Models;

namespace AppModels
{
    public static class AssetModels
    {
        public class AssetViewModel
        {
            public int ID { get; set; }
            public string Code { get; set; }
            public string Name { get; set; }
            public string Photo { get; set; }
            public DateTime? RegisteredDate { get; set; }
            public DateTime? PurchasedDate { get; set; }
            public string AssetGroup { get; set; }
            public int? ClassID { get; set; }
            public int? LocationID { get; set; }
            public int? DepartmentID { get; set; }
            public int? AssetStatusID { get; set; }
            public int? AssetUnitID { get; set; }
            public int? MaintenanceID { get; set; }
            public bool? IsContainer { get; set; }
            public bool? IsDepreciable { get; set; }
            public int? RefID { get; set; }
            public string RefCode { get; set; }
            public string Notes { get; set; }

            public AssetClass? AssetClassModel { get; set; }
            public DB.EF.Models.Location? AssetLocationModel { get; set; }
            public Department? DepartmentModel { get; set; }
            public List<AssetStatus>? StatusModel { get; set; }
            public List<AssetTag>? TagsList { get; set; }
        }

        public static AssetViewModel ToViewModel(this Asset asset)
        {
            if (asset == null) { return new(); }

            return new AssetViewModel
            {
                // Basic properties
                ID = asset.ID,
                Code = asset.Code,
                Name = asset.Name,
                Photo = asset.Photo,
                RegisteredDate = asset.RegisteredDate,
                PurchasedDate = asset.PurchasedDate,
                AssetGroup = asset.AssetGroup,

                // Foreign keys
                ClassID = asset.ClassID,
                LocationID = asset.LocationID,
                DepartmentID = asset.DepartmentID,
                AssetStatusID = asset.AssetStatusID,
                AssetUnitID = asset.AssetUnitID,
                MaintenanceID = asset.MaintenanceID,

                // Other properties
                IsContainer = asset.IsContainer,
                IsDepreciable = asset.IsDepreciable,
                RefID = asset.RefID,
                RefCode = asset.RefCode,
                Notes = asset.Notes,

                // Navigation / related properties
                TagsList = asset.AssetTags?.ToList(),
                AssetLocationModel = asset.Location,
                AssetClassModel = asset.Class,
                DepartmentModel = asset.Department
            };
        }
    }
}
