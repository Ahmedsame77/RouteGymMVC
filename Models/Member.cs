namespace RouteGymMVC.Models;

public class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public int BuildingNumber { get; set; }
    public string Street { get; set; } = "";
    public string City { get; set; } = "";

    public string Address => $"{BuildingNumber} {Street}, {City}";
}