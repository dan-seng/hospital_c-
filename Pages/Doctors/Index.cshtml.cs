using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Doctors;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Doctor> Doctors { get; set; } = new();
    public SelectList DepartmentOptions { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? DepartmentId { get; set; }

    public async Task OnGetAsync()
    {
        var departments = await _db.Departments.OrderBy(d => d.Name).ToListAsync();
        DepartmentOptions = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), DepartmentId);

        var query = _db.Doctors.Include(d => d.Department).AsQueryable();

        var userDeptId = User.GetDepartmentId();
        if (!User.IsAdmin() && userDeptId.HasValue)
        {
            query = query.Where(d => d.DepartmentId == userDeptId.Value);
        }

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim().ToLower();
            query = query.Where(d =>
                d.FullName.ToLower().Contains(term) ||
                d.Specialization.ToLower().Contains(term));
        }

        if (DepartmentId.HasValue)
        {
            query = query.Where(d => d.DepartmentId == DepartmentId.Value);
        }

        Doctors = await query.OrderBy(d => d.FullName).ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        if (!User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var doctor = await _db.Doctors
            .Include(d => d.Appointments)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (doctor is null)
        {
            TempData["ErrorMessage"] = "Doctor not found.";
            return RedirectToPage();
        }

        if (doctor.Appointments.Any())
        {
            TempData["ErrorMessage"] = $"Cannot delete '{doctor.FullName}' because they have existing appointments.";
            return RedirectToPage();
        }

        _db.Doctors.Remove(doctor);
        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Doctor '{doctor.FullName}' deleted.";
        return RedirectToPage();
    }
}
