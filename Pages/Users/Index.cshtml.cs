using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Users;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<User> Users { get; set; } = new();
    public SelectList DepartmentOptions { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? DepartmentId { get; set; }

    public async Task OnGetAsync()
    {
        var departments = await _db.Departments.OrderBy(d => d.Name).ToListAsync();
        DepartmentOptions = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), DepartmentId);

        var query = _db.Users
            .Include(u => u.Department)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim().ToLower();
            query = query.Where(u =>
                u.Username.ToLower().Contains(term) ||
                u.FullName.ToLower().Contains(term) ||
                u.Role.ToLower().Contains(term));
        }

        if (DepartmentId.HasValue)
        {
            query = query.Where(u => u.DepartmentId == DepartmentId.Value);
        }

        Users = await query
            .OrderBy(u => u.Department != null ? u.Department.Name : "")
            .ThenBy(u => u.FullName)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
        {
            return RedirectToPage();
        }

        var currentUsername = User.Identity?.Name;
        if (string.Equals(user.Username, currentUsername, StringComparison.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "You cannot delete the currently signed-in user.";
            return RedirectToPage();
        }

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = $"User '{user.Username}' deleted.";
        return RedirectToPage();
    }
}
