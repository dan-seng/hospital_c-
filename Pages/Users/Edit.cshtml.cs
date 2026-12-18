using System.ComponentModel.DataAnnotations;
using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Users;

public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public SelectList DepartmentOptions { get; set; } = default!;

    public class InputModel
    {
        public int Id { get; set; }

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

        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        [Display(Name = "New Password (optional)")]
        public string? NewPassword { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        Input = new InputModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Username = user.Username,
            Role = user.Role,
            DepartmentId = user.DepartmentId
        };

        await LoadDepartmentsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _db.Users.FindAsync(Input.Id);
        if (user is null)
        {
            return NotFound();
        }

        var username = Input.Username.Trim();
        if (await _db.Users.AnyAsync(u => u.Id != Input.Id && u.Username.ToLower() == username.ToLower()))
        {
            ModelState.AddModelError("Input.Username", "That username is already taken.");
        }

        Input.Role = AppRoles.Normalize(Input.Role);
        var departmentScoped = new[] { AppRoles.DepartmentHead, AppRoles.Doctor, AppRoles.Nurse, AppRoles.LabTechnician };
        if (departmentScoped.Contains(Input.Role) && !Input.DepartmentId.HasValue)
        {
            ModelState.AddModelError("Input.DepartmentId", "Select a department for this role.");
        }
        if (Input.Role is AppRoles.Admin or AppRoles.Receptionist)
        {
            Input.DepartmentId = null;
        }

        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync();
            return Page();
        }

        user.FullName = Input.FullName.Trim();
        user.Username = username;
        user.Role = Input.Role;
        user.DepartmentId = Input.DepartmentId;

        if (!string.IsNullOrWhiteSpace(Input.NewPassword))
        {
            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, Input.NewPassword);
        }

        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = $"User '{user.Username}' updated successfully.";
        return RedirectToPage("Index");
    }

    private async Task LoadDepartmentsAsync()
    {
        var departments = await _db.Departments.OrderBy(d => d.Name).ToListAsync();
        DepartmentOptions = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), Input.DepartmentId);
    }
}
