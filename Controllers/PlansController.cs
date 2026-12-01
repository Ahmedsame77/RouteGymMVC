using Microsoft.AspNetCore.Mvc;
using RouteGymMVC.Models;

namespace RouteGymMVC.Controllers
{
    public class PlansController : Controller
    {
        public IActionResult Index()
        {
            return View(PlanStore.Plans);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var plan = PlanStore.Plans.FirstOrDefault(p => p.Id == id);
            if (plan == null)
                return NotFound();

            if (!plan.IsActive)
                return BadRequest("Inactive plans cannot be edited.");

            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Plan updatedPlan)
        {
            var plan = PlanStore.Plans.FirstOrDefault(p => p.Id == updatedPlan.Id);
            if (plan == null)
                return NotFound();

            if (!plan.IsActive)
                return BadRequest("Inactive plans cannot be edited.");

            if (!ModelState.IsValid)
                return View(updatedPlan);

            plan.Name = updatedPlan.Name;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Description = updatedPlan.Description;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            var plan = PlanStore.Plans.FirstOrDefault(p => p.Id == id);
            if (plan == null)
                return NotFound();

            plan.IsActive = !plan.IsActive;
            return RedirectToAction(nameof(Index));
        }
        public IActionResult IndexTest()
        {
            return View();
        }
    }
}
