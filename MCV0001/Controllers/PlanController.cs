using MCV0001.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MCV0001.Controllers
{
    public class PlanController(GYMDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var Plans = await context.Plans.ToListAsync();

            return View(Plans);
        }
        public async Task<IActionResult> Details(int id)
        {
            var plan = await context.Plans.FirstOrDefaultAsync(x => x.Id == id);
            if (plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
    }

}
