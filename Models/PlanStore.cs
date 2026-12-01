namespace RouteGymMVC.Models
{
    // Sample in-memory data based on the plans supplied in the assignment template.
    // Replace this list with database access when the course database instructions are provided.
    public static class PlanStore
    {
        public static List<Plan> Plans { get; } = new()
        {
            new Plan { Id = 1, Name = "Basic Monthly", Price = 700, DurationDays = 30, Description = "Full gym floor access during staffed hours.", IsActive = true },
            new Plan { Id = 2, Name = "Standard Quarterly", Price = 1800, DurationDays = 90, Description = "Gym floor + group classes, one free PT session.", IsActive = true },
            new Plan { Id = 3, Name = "Premium Half-Year", Price = 3200, DurationDays = 180, Description = "Unlimited classes, locker and a monthly body scan.", IsActive = true },
            new Plan { Id = 4, Name = "Annual Elite", Price = 5500, DurationDays = 365, Description = "Everything included, 4 PT sessions and guest passes.", IsActive = true },
            new Plan { Id = 5, Name = "Student Monthly", Price = 450, DurationDays = 30, Description = "Off-peak access for students with a valid ID.", IsActive = false }
        };
    }
}
