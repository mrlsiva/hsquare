using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HSquare.Web.Models;

public class Plot : IEntity
{
    public int Id { get; set; }

    public int LayoutId { get; set; }

    [Required]
    [StringLength(100)]
    public string PlotCode { get; set; }
    [StringLength(100)]
    public string PlotNo { get; set; }
    [StringLength(100)]
    public string Block { get; set; }
    [StringLength(100)]
    public string PlotType { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal AreaSqFt { get; set; }
    [StringLength(100)]
    public string Facing { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal? RoadWidthFt { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal? RatePerSqFt { get; set; }
    [StringLength(100)]
    public string Status { get; set; }
    [StringLength(500)]
    public string Notes { get; set; }

    public PropertyLayout Layout { get; set; }
    public ICollection<PlotSale> Sales { get; set; }
    [NotMapped] public decimal? ReferencePrice => RatePerSqFt.HasValue ? AreaSqFt * RatePerSqFt.Value : (decimal?)null;
}
