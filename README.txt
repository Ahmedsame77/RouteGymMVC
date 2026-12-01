ROUTE GYM - ASP.NET CORE MVC

Project target: .NET 8.0
Open RouteGymMVC.csproj in Visual Studio 2022 (with the ASP.NET and web development workload).

Run:
1. Open the project.
2. Allow Visual Studio to restore/build.
3. Press F5 or Ctrl+F5.
4. Open /Plans/Index to see the plans page.

Implemented from the supplied Template:
- Shared layout for the common sidebar and top bar.
- MVC routing and links for Home and Plans.
- Current date in the top bar.
- Plans page renders one card per plan.
- Active/inactive badge and card styling.
- Price formatting with thousands separator.
- Edit page for active plans.
- POST action to activate/deactivate plans.
- Empty state when there are no plans.
- Original CSS, JavaScript, Bootstrap Icons, and images copied to wwwroot/assets.

IMPORTANT LIMITATION:
The supplied ZIP contained only the HTML template and assets. It did not include a database, database schema, EF model, connection string, or the Session 2 presentation. Therefore the five supplied example plans are stored in a static in-memory list (PlanStore), not a real database. Changes reset when the application restarts. The assignment comments say the plans should come from a database; connect PlanStore to the database according to your instructor's exact Session 2 instructions before claiming database integration.

The template also mentions that plans with active/upcoming memberships are locked. No membership data or database was supplied, so that membership-lock rule is shown in the UI note but cannot be enforced in this project.
