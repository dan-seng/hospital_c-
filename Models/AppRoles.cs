namespace HospitalMS.Models;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string DepartmentHead = "Department Head";
    public const string Doctor = "Doctor";
    public const string Nurse = "Nurse";
    public const string LabTechnician = "Lab Technician";
    public const string Receptionist = "Receptionist";

    // Backward-compat alias (existing seeded/DB values)
    public const string LabSupervisor = "Lab Supervisor";

    public static readonly string[] All =
    [
        Admin,
        DepartmentHead,
        Doctor,
        Nurse,
        LabTechnician,
        Receptionist
    ];

    public static bool IsLab(string? role) =>
        string.Equals(role, LabTechnician, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, LabSupervisor, StringComparison.OrdinalIgnoreCase);

    public static bool IsAdmin(string? role) =>
        string.Equals(role, Admin, StringComparison.OrdinalIgnoreCase);

    public static string Normalize(string? role)
    {
        if (string.IsNullOrWhiteSpace(role)) return Receptionist;
        if (IsLab(role)) return LabTechnician;
        // match known roles case-insensitively
        foreach (var r in All)
        {
            if (string.Equals(r, role.Trim(), StringComparison.OrdinalIgnoreCase))
                return r;
        }
        // keep unknown legacy values but trimmed
        return role.Trim();
    }
}
