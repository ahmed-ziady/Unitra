namespace Unitra.Application.Common.Security;

public static class UnitraRoles
{
    public const string Admin = "Admin";
    public const string PropertyManager = "PropertyManager";
    public const string Accountant = "Accountant";
    public const string MaintenanceStaff = "MaintenanceStaff";
    public const string Resident = "Resident";

    public static readonly string[] All =
    [
        Admin,
        PropertyManager,
        Accountant,
        MaintenanceStaff,
        Resident
    ];
}