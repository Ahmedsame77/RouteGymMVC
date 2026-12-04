namespace RouteGymMVC.Models;

public static class MembershipStore
{
    private static int _nextId = 1;
    private static readonly List<Membership> _memberships = new();

    public static IReadOnlyList<Membership> Memberships => _memberships;

    public static Membership Add(Membership membership)
    {
        membership.Id = _nextId++;
        _memberships.Add(membership);
        return membership;
    }

    public static Membership? CurrentOrUpcomingForMember(int memberId)
    {
        var today = DateTime.Today;

        return _memberships
            .Where(membership =>
                membership.MemberId == memberId &&
                !membership.IsCancelled &&
                membership.EndDate.Date >= today)
            .OrderBy(membership => membership.StartDate)
            .FirstOrDefault();
    }

    public static bool CancelForMember(int memberId)
    {
        var today = DateTime.Today;

        var membership = _memberships
            .Where(m =>
                m.MemberId == memberId &&
                !m.IsCancelled &&
                m.EndDate.Date >= today)
            .OrderBy(m => m.StartDate)
            .FirstOrDefault();

        if (membership is null)
            return false;

        membership.IsCancelled = true;
        return true;
    }

    public static void RemoveForMember(int memberId)
    {
        _memberships.RemoveAll(membership => membership.MemberId == memberId);
    }
}