namespace HSquare.Web.ViewModels;

public class DashboardVm
{
    public string LayoutName { get; set; }
    public string LayoutLocation { get; set; }

    // Plot status groups (Lists.PlotGroup)
    public int TotalPlots { get; set; }
    public int AvailablePlots { get; set; }
    public int AdvanceBookedPlots { get; set; }
    public int InProgressPlots { get; set; }
    public int SoldPlots { get; set; }
    public int OnHoldPlots { get; set; }
    public decimal SoldPercent => TotalPlots == 0 ? 0 : Math.Round(SoldPlots * 100m / TotalPlots, 1);

    public decimal TotalPlotSaleValue { get; set; }
    public decimal CustomerCollections { get; set; }       // Total Income
    public decimal OwnerPayments { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetCollectionsAfterExpenses => CustomerCollections - TotalExpenses;
    public decimal OutstandingFromCustomers => TotalPlotSaleValue - CustomerCollections;
    public decimal OwnerAgreementValue { get; set; }
    public decimal OwnerPaymentBalance => OwnerAgreementValue - OwnerPayments;
    public decimal FinanceReceived { get; set; }
    public decimal FinanceReturned { get; set; }
    public decimal FinanceNetHeld => FinanceReceived - FinanceReturned;
    public decimal CommissionTotal { get; set; }
    public decimal CommissionPaid { get; set; }

    public List<PlotTile> Plots { get; set; } = new();
}

public class PlotTile
{
    public int Id { get; set; }
    public string PlotCode { get; set; }
    public string PlotNo { get; set; }
    public string Block { get; set; }
    public decimal AreaSqFt { get; set; }
    public string Facing { get; set; }
    public string Status { get; set; }
    public string Group { get; set; }
    public string CustomerName { get; set; }
    public string BrokerName { get; set; }
    public decimal? SalePrice { get; set; }
    public decimal Collected { get; set; }
}
