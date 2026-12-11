using System;
using System.ComponentModel.DataAnnotations;

public class LocationViewModel
{
    public int ID { get; set; }

    [Display(Name = "Code")]
    [StringLength(50)]
    public string? Code { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [Display(Name = "Title (English)")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Title (Arabic)")]
    [StringLength(200)]
    public string? TitleAr { get; set; }

    [Display(Name = "Parent Location")]
    public int? ParentID { get; set; }

    [Display(Name = "Image Path")]
    public string? Image { get; set; }

    [Display(Name = "Reference ID")]
    public int? RefID { get; set; }

    [Display(Name = "Reference Code")]
    public string? RefCode { get; set; }

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; } = true;

    public string? Nature { get; set; }

    [Display(Name = "Date Added")]
    public DateTime? AddDate { get; set; }

    [Display(Name = "Last Updated")]
    public DateTime? UpdateOn { get; set; }

    public long? TransactionID { get; set; }

    [DataType(DataType.MultilineText)]
    public string? Remarks { get; set; }
}
