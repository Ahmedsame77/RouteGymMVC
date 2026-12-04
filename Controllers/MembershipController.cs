using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RouteGymMVC.Models;

namespace RouteGymMVC.Controllers;

public class MembershipController : Controller
{
    public IActionResult Index()
    {
        var today = DateTime.Today;
        var results = new List<MembershipViewModel>();

        foreach (var membership in MembershipStore.Memberships)
        {
            if (membership.IsCancelled)
                continue;

            var member = MemberStore.FindById(membership.MemberId);
            var plan = PlanStore.Plans.FirstOrDefault(p => p.Id == membership.PlanId);

            if (member is null || plan is null)
                continue;

            var status = membership.StartDate.Date > today
                ? "Upcoming"
                : membership.EndDate.Date >= today
                    ? "Active"
                    : "Expired";

            // صفحة Index تعرض العضويات الحالية والقادمة فقط.
            if (status == "Expired")
                continue;

            results.Add(new MembershipViewModel
            {
                MemberId = member.Id,
                MemberName = member.Name,
                PlanName = plan.Name,
                StartDate = membership.StartDate,
                EndDate = membership.EndDate,
                RemainingDays = Math.Max(
                    0,
                    (int)Math.Ceiling((membership.EndDate.Date - today).TotalDays)),
                Status = status
            });
        }

        return View(results);
    }

    [HttpGet]
    public IActionResult Create(int? memberId)
    {
        var model = new CreateMembershipViewModel();

        if (memberId.HasValue)
            model.MemberId = memberId.Value;

        return View(PopulateOptions(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateMembershipViewModel model)
    {
        var member = MemberStore.FindById(model.MemberId);
        var plan = PlanStore.Plans.FirstOrDefault(p => p.Id == model.PlanId);

        if (member is null)
            ModelState.AddModelError(nameof(model.MemberId), "Select a valid member.");

        if (plan is null || !plan.IsActive)
            ModelState.AddModelError(nameof(model.PlanId), "Select an active plan.");

        if (MembershipStore.CurrentOrUpcomingForMember(model.MemberId) is not null)
            ModelState.AddModelError("", "This member already has a current or upcoming membership.");

        if (!ModelState.IsValid)
            return View(PopulateOptions(model));

        var startDate = model.StartDate!.Value.Date;

        MembershipStore.Add(new Membership
        {
            MemberId = member!.Id,
            PlanId = plan!.Id,
            StartDate = startDate,
            EndDate = startDate.AddDays(plan.DurationDays)
        });

        TempData["SuccessMessage"] = "Membership created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(int memberId)
    {
        if (MembershipStore.CancelForMember(memberId))
            TempData["SuccessMessage"] = "Membership cancelled.";
        else
            TempData["ErrorMessage"] = "No current membership was found.";

        return RedirectToAction(nameof(Index));
    }

    private static CreateMembershipViewModel PopulateOptions(
        CreateMembershipViewModel model)
    {
        model.Members = MemberStore.Members
            .Select(member => new SelectListItem(
                member.Name,
                member.Id.ToString(),
                member.Id == model.MemberId))
            .ToList();

        model.Plans = PlanStore.Plans
            .Where(plan => plan.IsActive)
            .Select(plan => new SelectListItem(
                $"{plan.Name} — {plan.Price:N0} EGP",
                plan.Id.ToString(),
                plan.Id == model.PlanId))
            .ToList();

        return model;
    }
}