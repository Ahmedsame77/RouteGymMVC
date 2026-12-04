using System.ComponentModel.DataAnnotations;

namespace RouteGymMVC.Models;

public enum Gender
{
    Male,
    Female
}

public class CreateMemberViewModel
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, Phone]
    public string Phone { get; set; } = "";

    [Required, DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [Required]
    public Gender? Gender { get; set; }

    [Range(1, 9000)]
    public int BuildingNumber { get; set; }

    [Required]
    [RegularExpression(@"^[\p{L}\p{N}\s.'-]+$")]
    public string Street { get; set; } = "";

    [Required]
    [RegularExpression(@"^[\p{L}\p{N}\s.'-]+$")]
    public string City { get; set; } = "";
}

public class UpdateMemberViewModel
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, Phone]
    public string Phone { get; set; } = "";

    [Range(1, 9000)]
    public int BuildingNumber { get; set; }

    [Required]
    [RegularExpression(@"^[\p{L}\p{N}\s.'-]+$")]
    public string Street { get; set; } = "";

    [Required]
    [RegularExpression(@"^[\p{L}\p{N}\s.'-]+$")]
    public string City { get; set; } = "";
}

public class MemberViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public Gender Gender { get; set; }
}

public class MemberDetailsViewModel
{   
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public Gender Gender { get; set; }
    public string DateOfBirth { get; set; } = "";
    public string Address { get; set; } = "";

    public string? MembershipStatus { get; set; }
    public string? PlanName { get; set; }
    public string? MembershipStartDate { get; set; }
    public string? MembershipEndDate { get; set; }
}

public class MembershipViewModel
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public string PlanName { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int RemainingDays { get; set; }
    public string Status { get; set; } = "";
}