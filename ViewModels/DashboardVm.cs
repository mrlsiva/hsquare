namespace HSquare.Web.ViewModels;

public class DashboardVm
{
    public int TotalPlots { get; set; }
    public int AvailablePlots { get; set; }
    public int BookedPlots { get; set; }
    public int SoldPlots { get; set; }
    public decimal TotalPlotSaleValue { get; set; }
    public decimal CustomerCollections { get; set; }
    public decimal OwnerPayments { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetCollectionsAfterExpenses => CustomerCollections - TotalExpenses;
    public decimal OutstandingFromCustomers => TotalPlotSaleValue - CustomerCollections;
    public decimal OwnerAgreementValue { get; set; }
    public decimal OwnerPaymentBalance => OwnerAgreementValue - OwnerPayments;
    public decimal FinanceReceived { get; set; }
    public decimal FinanceReturned { get; set; }
    public decimal FinanceNetHeld => FinanceReceived - FinanceReturned;
}
