using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HSquare.Web.Models;

public class PropertyLayout : IEntity
{
    public int Id { get; set; }
    public bool IsActive { get; set; } = true;

    [Required]
    [StringLength(150)]
    public string Name { get; set; }
    [StringLength(150)]
    public string Location { get; set; }
    [StringLength(150)]
    public string OwnerName { get; set; }
    [StringLength(100)]
    public string OwnerContact { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal? TotalLandArea { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal LandPurchaseCost { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal OtherCosts { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal AgreementValue { get; set; }
    [Column(TypeName = "date")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime? AgreementDate { get; set; }
    [Column(TypeName = "date")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime? AgreementEndDate { get; set; }
    [StringLength(100)]
    public string Status { get; set; }
    [StringLength(500)]
    public string Remarks { get; set; }

    public ICollection<Plot> Plots { get; set; }

    [NotMapped] public decimal TotalInvestment => LandPurchaseCost + OtherCosts;
}
