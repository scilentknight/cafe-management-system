namespace CafeManager.Web.Constants;

/// <summary>
/// System role names. Adding new roles only requires adding a constant here
/// and registering it in the seeder.
/// </summary>
public static class Roles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Staff = "Staff";

    public static readonly string[] All = { SuperAdmin, Admin, Manager, Staff };
}
