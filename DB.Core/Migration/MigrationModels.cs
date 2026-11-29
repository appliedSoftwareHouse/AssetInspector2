using System.ComponentModel.DataAnnotations;

namespace DB.Core.Migration
{
    public class ResponseDto<T>
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public int Count { get; set; }
        public int TotalCount { get; set; }
        public T? ReturnedData { get; set; }
        public List<string>? Errors { get; set; } = new();
        public List<string>? InfoMessages { get; set; } = new();
        public DateTime ResponseTime { get; set; } = DateTime.UtcNow;
    }


    public class AssetViewModel
    {
        public int AssetID { get; set; }
        [Required]
        public string AssetName { get; set; }
        public decimal Weight { get; set; }
        public decimal Price { get; set; }
        public int? FormID { get; set; }
        [Required]
        public int ClassID { get; set; }
        [Required]
        public int LocationID { get; set; }
        public string? ManufactureSN { get; set; }
        public int AssetStateID { get; set; }
        public int WeightUnitID { get; set; }
        public int AssetUnitID { get; set; }
        public int? GuardianShipID { get; set; }
        public double Quantity { get; set; }
        public bool IsContainer { get; set; }
        public int AssetCode { get; set; }
        public string? AssetGroupCode { get; set; }
        public decimal? OriginalPrice { get; set; }
        public decimal? CostPrice { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? ExtraUnitCost { get; set; }
        public decimal? ProfitUnitAmount { get; set; }
        public string? AssetPhoto { get; set; }
        [Required]
        public List<AssetTag> TagList { get; set; }
        public List<CustomFieldsViewModel> CustomFieldsValue { get; set; }
        public bool IsRecieved { get; set; }
        public bool IsPennding { get; set; }
        public LocationViewModel Location { get; set; }
        public ClassViewModel Classification { get; set; }
        public EmployeeViewModel? AssetGuardian { get; set; }
        public int? RefID { get; set; }
        public string? RefCode { get; set; }
        public string? ExternalReferenceID { get; set; }
        public DateTime? PurchasedDate { get; set; }
    }
}

public class AssetTag
{
    public string TagID { get; set; }

    public string ShowTagID { get; set; }

    public string TagType { get; set; }

    public string TagTypeKey { get; set; }
}

public class CustomFieldsViewModel
{
    public int FieldValueID { get; set; }
    public int FieldID { get; set; }
    public int AssetID { get; set; }
    public string TitleAR { get; set; }
    public string TitleEN { get; set; }
    public string FieldValue { get; set; }
    public DateTime LastUpdateTime { get; set; }

}

public class LocationViewModel
{
    public int LocationID { get; set; }

    public string? LocationRefID { get; set; }

    public string? LocationExternalReferenceID { get; set; }

    public int? ParentLocationID { get; set; }

    public string LocationName { get; set; }

    public string? LocationNameEn { get; set; }

    public string LocationFullName { get; set; }

    public string LocationParentPath { get; set; }

    public string LocationCode { get; set; }

    public string? LevelNodeCode { get; set; }

    public int? LocationTypeID { get; set; }

    public bool? HasChiled { get; set; }

    public bool? Isfav { get; set; }

    public bool? IsAuthrize { get; set; }

    public int? RefID { get; set; }
    public string? RefCode { get; set; }

}

public class ClassViewModel
{
    public int ClassID { get; set; }
    public int? ClassRefId { get; set; }
    public string? ClassRefCode { get; set; }
    public int? ClassParentID { get; set; }
    public string ClassName { get; set; }
    public string? ClassNameEn { get; set; }
    public string ParentClassPath { get; set; }
    public string ClassCode { get; set; }
    public int ClassTypeID { get; set; }
    public string? ClassImageName { get; set; }
    public decimal DefualtPrice { get; set; }
    public decimal? DefualtUnitPrice { get; set; }
    public decimal? DefualtExtraUnitCost { get; set; }
    public decimal? DefaultSalePrice { get; set; }
    public decimal? DefaultProfitUnitAmount { get; set; }
    public decimal? VAT { get; set; }
    public int? DefualtUnit { get; set; }
    public int? WeightDefualtUnit { get; set; }
    public bool? HasChiled { get; set; }
    public bool? Isfav { get; set; }
    public int? ContainerModeID { get; set; }
    public bool? ContainerHaveFixedExtraCost { get; set; }
    public string? ClassExternalReferenceId { get; set; }

}


public class EmployeeViewModel
{
    public int EmployeeID { get; set; }
    public string EmployeeName { get; set; }
    public string EmployeeSocialID { get; set; }
    public int DepartmentID { get; set; }
    public int? RefID { get; set; }
    public string? RefCode { get; set; }
    public string? EmployeeExternalReferenceID { get; set; }
    public string? EmployeePhoto { get; set; }
    public bool IsTrackable { get; set; }
    public DepartmentViewModel? Department { get; set; }

}

public class DepartmentViewModel
{
    [Required]
    public int DepartmentID { get; set; }
    public int? DepartmentRefID { get; set; }
    public string? DepartmentRefcode { get; set; }
    public string DepartmentCode { get; set; } = null!;
    [Required]
    public string DepartmentName { get; set; } = null!;
    [Required]
    public int LocationID { get; set; }
    //[Required]
    //public Guid TransactionID { get; set; }
    public LocationViewModel? DepartmentLocation { get; set; }
    public string? IntgID { get; set; }

}

