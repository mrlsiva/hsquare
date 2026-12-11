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
        var vm = new DashboardVm
        {
            TotalPlots = await _db.Plots.CountAsync(p => p.LayoutId == layoutId),
            AvailablePlots = await _db.Plots.CountAsync(p => p.LayoutId == layoutId && p.Status == "Available"),
            BookedPlots = await _db.Plots.CountAsync(p => p.LayoutId == layoutId && (p.Status == "Booked" || p.Status == "Reserved")),
            SoldPlots = await _db.Plots.CountAsync(p => p.LayoutId == layoutId && p.Status == "Sold"),
            TotalPlotSaleValue = await _db.PlotSales.Where(s => s.LayoutId == layoutId && s.Status != "Cancelled").SumAsync(s => (decimal?)s.NegotiatedPrice) ?? 0,
            CustomerCollections = await _db.CustomerTransactions.Where(t => t.LayoutId == layoutId).SumAsync(t => (decimal?)t.Amount) ?? 0,
            OwnerPayments = await _db.OwnerPayments.Where(p => p.LayoutId == layoutId).SumAsync(p => (decimal?)p.Amount) ?? 0,
            TotalExpenses = await _db.Expenses.Where(x => x.LayoutId == layoutId).SumAsync(x => (decimal?)x.Amount) ?? 0,
            OwnerAgreementValue = await _db.PropertyLayouts.Where(p => p.Id == layoutId).SumAsync(p => (decimal?)p.AgreementValue) ?? 0,
            FinanceReceived = await _db.FinanceTransactions.Where(t => t.LayoutId == layoutId).SumAsync(t => (decimal?)t.AmountReceived) ?? 0,
            FinanceReturned = await _db.FinanceTransactions.Where(t => t.LayoutId == layoutId).SumAsync(t => (decimal?)t.AmountReturned) ?? 0,
        };
        return View(vm);
    }

    public IActionResult Error() => Content("An unexpected error occurred.");
}
