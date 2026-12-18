using System.Security.Claims;
using HospitalMS.Models;

namespace HospitalMS.Data;

public static class UserClaimsExtensions
{
    public static bool IsAdmin(this ClaimsPrincipal user) =>
        user.IsInRole(AppRoles.Admin);

    public static bool IsDepartmentHead(this ClaimsPrincipal user) =>
        user.IsInRole(AppRoles.DepartmentHead);

    public static bool IsDoctor(this ClaimsPrincipal user) =>
        user.IsInRole(AppRoles.Doctor);

    public static bool IsNurse(this ClaimsPrincipal user) =>
        user.IsInRole(AppRoles.Nurse);

    public static bool IsLabUser(this ClaimsPrincipal user) =>
        user.IsInRole(AppRoles.LabTechnician) || user.IsInRole(AppRoles.LabSupervisor);

    public static bool IsReceptionist(this ClaimsPrincipal user) =>
        user.IsInRole(AppRoles.Receptionist);

    public static string? GetRole(this ClaimsPrincipal user) =>
        user.FindFirst(ClaimTypes.Role)?.Value;

    public static int? GetDepartmentId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirst("DepartmentId")?.Value;
        return int.TryParse(raw, out var id) ? id : null;
    }

    public static string? GetDepartmentName(this ClaimsPrincipal user) =>
        user.FindFirst("DepartmentName")?.Value;

    public static string HomePageForRole(string? role)
    {
        // All roles land on /Index; Index renders the role-specific dashboard.
        return "/Index";
    }
}
