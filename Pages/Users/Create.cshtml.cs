using System.ComponentModel.DataAnnotations;
using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Users;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public SelectList DepartmentOptions { get; set; } = default!;

    public static readonly string[] RoleList = AppRoles.All;

    public static readonly string[] DepartmentScopedRoles =
    [
        AppRoles.DepartmentHead,
        AppRoles.Doctor,
        AppRoles.Nurse,
        AppRoles.LabTechnician
    ];

    public class InputModel
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50)]
        public string Username { get; set; } = "";

        [Required(ErrorMessage = "Role is required.")]
        [StringLength(30)]
        public string Role { get; set; } = "Staff";

        [Display(Name = "Department")]
        public int? DepartmentId { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";
    }

    public async Task OnGetAsync(int? departmentId = null)
    {
        if (departmentId.HasValue)
        {
            Input.DepartmentId = departmentId;
        }
        await LoadDepartmentsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var username = Input.Username.Trim();
        if (await _db.Users.AnyAsync(u => u.Username.ToLower() == username.ToLower()))
        {
            ModelState.AddModelError("Input.Username", "That username is already taken.");
        }

        Input.Role = AppRoles.Normalize(Input.Role);
        if (DepartmentScopedRoles.Contains(Input.Role) && !Input.DepartmentId.HasValue)
        {
            ModelState.AddModelError("Input.DepartmentId", "Select a department for this role.");
        }
        if (Input.Role is AppRoles.Admin or AppRoles.Receptionist)
        {
            Input.DepartmentId = null; // these roles are org-wide
        }

        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync();
            return Page();
        }

        var hasher = new PasswordHasher<User>();
        var user = new User
        {
            Username = username,
            FullName = Input.FullName.Trim(),
            Role = Input.Role,
            DepartmentId = Input.DepartmentId
        };
        user.PasswordHash = hasher.HashPassword(user, Input.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"User '{user.Username}' created successfully.";
        return RedirectToPage("Index");
    }

    private async Task LoadDepartmentsAsync()
    {
        var departments = await _db.Departments.OrderBy(d => d.Name).ToListAsync();
        DepartmentOptions = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), Input.DepartmentId);
    }
}
