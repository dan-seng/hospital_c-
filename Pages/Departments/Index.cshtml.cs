using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Departments;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Department> Departments { get; set; } = new();

    // Search comes from the URL: /Departments?Search=Surg
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    
    [TempData]
    public string? Message { get; set; }

    public async Task OnGetAsync()
    {
        var query = _db.Departments
            .Include(d => d.Doctors)
            .Include(d => d.Users)
            .AsQueryable();

        var userDeptId = User.GetDepartmentId();
        if (!User.IsAdmin() && userDeptId.HasValue)
        {
            query = query.Where(d => d.Id == userDeptId.Value);
        }

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim().ToLower();
            query = query.Where(d =>
                d.Name.ToLower().Contains(term) ||
                (d.Location != null && d.Location.ToLower().Contains(term)) ||
                (d.Description != null && d.Description.ToLower().Contains(term)));
        }

        Departments = await query.OrderBy(d => d.Name).ToListAsync();
    }

    // Runs when the per-row Delete button is clicked
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        if (!User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var dept = await _db.Departments
            .Include(d => d.Doctors)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (dept != null)
        {
            if (dept.Doctors.Any())
            {
                TempData["ErrorMessage"] = $"Cannot delete '{dept.Name}' because it has assigned doctors.";
                return RedirectToPage();
            }

            _db.Departments.Remove(dept);
            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Department '{dept.Name}' deleted.";
        }
        return RedirectToPage();
    }
}