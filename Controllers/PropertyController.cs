using HSquare.Web.Data; using HSquare.Web.Models; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace HSquare.Web.Controllers;
[Authorize(Roles = Roles.Admin)]
public class PropertyController : CrudController<PropertyLayout> { public PropertyController(AppDbContext db):base(db){} protected override IQueryable<PropertyLayout> Query()=>Set.AsNoTracking().OrderBy(x=>x.Name); }
