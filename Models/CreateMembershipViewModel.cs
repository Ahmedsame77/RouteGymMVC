using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RouteGymMVC.Models;

public class CreateMembershipViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a member.")]
    public int MemberId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a plan.")]
    public int PlanId { get; set; }

    [Required, DataType(DataType.Date)]
    public DateTime? StartDate { get; set; } = DateTime.Today;

    public List<SelectListItem> Members { get; set; } = new();
    public List<SelectListItem> Plans { get; set; } = new();
}