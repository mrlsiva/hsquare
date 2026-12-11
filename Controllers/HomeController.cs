using HSquare.Web.Data;
using HSquare.Web.Models;
using HSquare.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HSquare.Web.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index()
    {
        if (User.IsInRole(Roles.Broker)) return RedirectToAction("Index", "BrokerPortal");
        if (!int.TryParse(HttpContext.Session.GetString("LayoutId"), out var layoutId)) return RedirectToAction("Select", "Layouts");
        var layout = await _db.PropertyLayouts.AsNoTracking().FirstOrDefaultAsync(l => l.Id == layoutId);
        if (layout == null) return RedirectToAction("Select", "Layouts");

        // Plot grid: every plot of this layout with its current customer, broker, active sale and collections.
        var plots = await _db.Plots.AsNoTracking().Where(p => p.LayoutId == layoutId).ToListAsync();
        var customers = await _db.Customers.AsNoTracking().Where(c => c.LayoutId == layoutId).Include(c => c.Broker).ToListAsync();
        var sales = await _db.PlotSales.AsNoTracking().Where(s => s.LayoutId == layoutId && s.Status != "Cancelled").Include(s => s.Customer).ThenInclude(c => c.Broker).ToListAsync();
        var collected = await _db.CustomerTransactions.AsNoTracking().Where(t => t.LayoutId == layoutId)
            .GroupBy(t => t.PlotId).Select(g => new { PlotId = g.Key, Amount = g.Sum(t => t.Amount) }).ToListAsync();

        var tiles = plots.Select(p =>
        {
            var sale = sales.FirstOrDefault(s => s.PlotId == p.Id);
            var cust = sale?.Customer ?? customers.FirstOrDefault(c => c.PlotId == p.Id);
            return new PlotTile
            {
                Id = p.Id, PlotCode = p.PlotCode, PlotNo = p.PlotNo, Block = p.Block, AreaSqFt = p.AreaSqFt, Facing = p.Facing,
                Status = string.IsNullOrEmpty(p.Status) ? "Available" : p.Status,
                Group = Lists.PlotGroup(p.Status),
                CustomerName = cust?.Name,
                BrokerName = cust == null ? null : (cust.Broker?.Name ?? "Direct"),
                SalePrice = sale?.NegotiatedPrice,
                Collected = collected.Where(c => c.PlotId == p.Id).Sum(c => c.Amount)
            };
        }).OrderBy(t => t.Block).ThenBy(t => NaturalKey(t.PlotNo ?? t.PlotCode)).ThenBy(t => t.PlotCode).ToList();

        var vm = new DashboardVm
        {
            LayoutName = layout.Name,
            LayoutLocation = layout.Location,
            Plots = tiles,
            TotalPlots = tiles.Count,
            AvailablePlots = tiles.Count(t => t.Group == "Available"),
            AdvanceBookedPlots = tiles.Count(t => t.Group == "Advance / Booked"),
            InProgressPlots = tiles.Count(t => t.Group == "In Progress"),
            SoldPlots = tiles.Count(t => t.Group == "Sold"),
            OnHoldPlots = tiles.Count(t => t.Group == "On Hold / Cancelled"),
            TotalPlotSaleValue = sales.Sum(s => s.NegotiatedPrice),
            CustomerCollections = await _db.CustomerTransactions.Where(t => t.LayoutId == layoutId).SumAsync(t => (decimal?)t.Amount) ?? 0,
            OwnerPayments = await _db.OwnerPayments.Where(p => p.LayoutId == layoutId).SumAsync(p => (decimal?)p.Amount) ?? 0,
            TotalExpenses = await _db.Expenses.Where(x => x.LayoutId == layoutId).SumAsync(x => (decimal?)x.Amount) ?? 0,
            OwnerAgreementValue = layout.AgreementValue,
            FinanceReceived = await _db.FinanceTransactions.Where(t => t.LayoutId == layoutId).SumAsync(t => (decimal?)t.AmountReceived) ?? 0,
            FinanceReturned = await _db.FinanceTransactions.Where(t => t.LayoutId == layoutId).SumAsync(t => (decimal?)t.AmountReturned) ?? 0,
            CommissionTotal = await _db.BrokerCommissions.Where(c => c.LayoutId == layoutId).SumAsync(c => (decimal?)c.CommissionAmount) ?? 0,
            CommissionPaid = await _db.BrokerCommissions.Where(c => c.LayoutId == layoutId).SumAsync(c => (decimal?)c.PaidAmount) ?? 0,
        };
        return View(vm);
    }

    // "P2" < "P10": pad the digits so plot numbers sort naturally.
    private static string NaturalKey(string s) =>
        System.Text.RegularExpressions.Regex.Replace(s ?? "", @"\d+", m => m.Value.PadLeft(8, '0'));

    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
    public IActionResult Error() => Content("An unexpected error occurred.");
}
