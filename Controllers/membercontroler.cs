using Microsoft.AspNetCore.Mvc;
using RouteGymMVC.Models;

namespace RouteGymMVC.Controllers;

public class MemberController : Controller
{
    public IActionResult Index()
    {
        var members = MemberStore.Members.Select(member => new MemberViewModel
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            Phone = member.Phone,
            Gender = member.Gender
        });

        return View(members);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateMemberViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateMemberViewModel model)
    {
        if (MemberStore.EmailExists(model.Email))
            ModelState.AddModelError(nameof(model.Email), "This email is already in use.");

        if (MemberStore.PhoneExists(model.Phone))
            ModelState.AddModelError(nameof(model.Phone), "This phone number is already in use.");

        if (!ModelState.IsValid)
            return View(model);

        var member = new Member
        {
            Name = model.Name,
            Email = model.Email,
            Phone = model.Phone,
            DateOfBirth = model.DateOfBirth!.Value,
            Gender = model.Gender!.Value,
            BuildingNumber = model.BuildingNumber,
            Street = model.Street,
            City = model.City
        };

        MemberStore.Add(member);
        TempData["SuccessMessage"] = "Member added successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var member = MemberStore.FindById(id);

        if (member is null)
            return NotFound();

        return View(ToDetailsViewModel(member));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var member = MemberStore.FindById(id);

        if (member is null)
            return NotFound();

        return View(new UpdateMemberViewModel
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            Phone = member.Phone,
            BuildingNumber = member.BuildingNumber,
            Street = member.Street,
            City = member.City
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(UpdateMemberViewModel model)
    {
        var member = MemberStore.FindById(model.Id);

        if (member is null)
            return NotFound();

        if (MemberStore.EmailExists(model.Email, model.Id))
            ModelState.AddModelError(nameof(model.Email), "This email is already in use.");

        if (MemberStore.PhoneExists(model.Phone, model.Id))
            ModelState.AddModelError(nameof(model.Phone), "This phone number is already in use.");

        if (!ModelState.IsValid)
            return View(model);

        member.Email = model.Email;
        member.Phone = model.Phone;
        member.BuildingNumber = model.BuildingNumber;
        member.Street = model.Street;
        member.City = model.City;

        TempData["SuccessMessage"] = "Member updated successfully.";
        return RedirectToAction(nameof(Details), new { id = member.Id });
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var member = MemberStore.FindById(id);

        if (member is null)
            return NotFound();

        return View(ToDetailsViewModel(member));
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        if (MembershipStore.CurrentOrUpcomingForMember(id) is not null)
        {
            TempData["ErrorMessage"] =
                "Cancel the current membership before deleting this member.";

            return RedirectToAction(nameof(Delete), new { id });
        }

        if (!MemberStore.Remove(id))
            return NotFound();

        TempData["SuccessMessage"] = "Member deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public IActionResult Picture(int id)
    {
        if (MemberStore.FindById(id) is null)
            return NotFound();

        var imagePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "assets",
            "images",
            "default-avatar.png");

        if (!System.IO.File.Exists(imagePath))
            return NotFound();

        return PhysicalFile(imagePath, "image/png");
    }

    private static MemberDetailsViewModel ToDetailsViewModel(Member member)
    {
        var membership = MembershipStore.CurrentOrUpcomingForMember(member.Id);
        var plan = membership is null
            ? null
            : PlanStore.Plans.FirstOrDefault(p => p.Id == membership.PlanId);

        string? status = null;

        if (membership is not null)
        {
            status = membership.StartDate.Date > DateTime.Today
                ? "Upcoming"
                : "Active";
        }

        return new MemberDetailsViewModel
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            Phone = member.Phone,
            Gender = member.Gender,
            DateOfBirth = member.DateOfBirth.ToString("d MMM yyyy"),
            Address = member.Address,
            MembershipStatus = status,
            PlanName = plan?.Name,
            MembershipStartDate = membership?.StartDate.ToString("d MMM yyyy"),
            MembershipEndDate = membership?.EndDate.ToString("d MMM yyyy")
        };
    }
}