using HSquare.Web.Data;
using Microsoft.AspNetCore.Authorization;
using HSquare.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HSquare.Web.Controllers;

[Authorize(Roles = Roles.Finance)]
public class PlotsController : CrudController<Plot>
{
    public PlotsController(AppDbContext db) : base(db) { }

    protected override IQueryable<Plot> Query() => Set.AsNoTracking().Where(p => !SelectedLayoutId.HasValue || p.LayoutId == SelectedLayoutId.Value).OrderBy(p => p.PlotCode);

    protected override async Task<bool> Validate(Plot m)
    {
        if (await Set.AnyAsync(x => x.PlotCode == m.PlotCode && x.LayoutId == SelectedLayoutId && x.Id != m.Id))
        {
            ModelState.AddModelError(nameof(m.PlotCode), "This Plot ID already exists.");
            return false;
        }
        return true;
    }

    protected override Task BeforeSave(Plot m)
    {
        if (SelectedLayoutId.HasValue) m.LayoutId = SelectedLayoutId.Value;
        if (string.IsNullOrWhiteSpace(m.Status)) m.Status = "Available";
        return Task.CompletedTask;
    }
}
