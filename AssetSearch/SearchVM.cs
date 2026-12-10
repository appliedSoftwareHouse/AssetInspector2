using System.ComponentModel.DataAnnotations;

namespace AssetSearch
{
    public class SearchVM
    {
        [Display(Name = "Asset ID")]
        public int? ID { get; set; }

        [Display(Name = "Asset Code")]
        public string? AssetCode { get; set; }

        [Display(Name = "Asset Name")]
        public string? Name { get; set; }

        [Display(Name = "Registered Date (From)")]
        [DataType(DataType.Date)]
        public DateTime? RegisteredDate1 { get; set; }

        [Display(Name = "Registered Date (To)")]
        [DataType(DataType.Date)]
        public DateTime? RegisteredDate2 { get; set; }

        [Display(Name = "Purchased Date (From)")]
        [DataType(DataType.Date)]
        public DateTime? PurchasedDate1 { get; set; }

        [Display(Name = "Purchased Date (To)")]
        [DataType(DataType.Date)]
        public DateTime? PurchasedDate2 { get; set; }

        [Display(Name = "Date Added (From)")]
        [DataType(DataType.Date)]
        public DateTime? AddDate1 { get; set; }

        [Display(Name = "Date Added (To)")]
        [DataType(DataType.Date)]
        public DateTime? AddDate2 { get; set; }

        [Display(Name = "Asset Class")]
        public int? ClassID { get; set; }

        [Display(Name = "Location")]
        public int? LocationID { get; set; }

        [Display(Name = "Department")]
        public int? DepartmentID { get; set; }

        [Display(Name = "Asset States")]
        public List<int>? AssetStateIDs { get; set; }

        [Display(Name = "Reference ID")]
        public int? RefID { get; set; }

        [Display(Name = "Reference Code")]
        public string? RefCode { get; set; }

        [Display(Name = "Asset Tags")]
        public string? Tag { get; set; }
    }
}
