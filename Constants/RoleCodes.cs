namespace NhaMinh.API.Constants;

public static class RoleCodes
{
    public const string Admin = "Admin";
    public const string Staff = "Staff";
    public const string Barista = "Barista";
    public const string Server = "Server";
    public const string Customer = "Customer";

    public static bool IsEmployee(string? role) =>
        string.Equals(role, Admin, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, Staff, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, Barista, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, Server, StringComparison.OrdinalIgnoreCase);
}
