namespace RouteGymMVC.Models;

public static class MemberStore
{
    private static int _nextId = 1;
    private static readonly List<Member> _members = new();

    public static IReadOnlyList<Member> Members => _members;

    public static Member? FindById(int id)
    {
        return _members.FirstOrDefault(member => member.Id == id);
    }

    public static bool EmailExists(string email, int exceptId = 0)
    {
        return _members.Any(member =>
            member.Id != exceptId &&
            string.Equals(member.Email, email, StringComparison.OrdinalIgnoreCase));
    }

    public static bool PhoneExists(string phone, int exceptId = 0)
    {
        return _members.Any(member =>
            member.Id != exceptId && member.Phone == phone);
    }

    public static Member Add(Member member)
    {
        member.Id = _nextId++;
        _members.Add(member);
        return member;
    }

    public static bool Remove(int id)
    {
        var member = FindById(id);

        if (member is null)
            return false;

        _members.Remove(member);
        return true;
    }
}