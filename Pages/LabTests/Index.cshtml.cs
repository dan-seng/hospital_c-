using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.LabTests;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<LabTest> LabTests { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    public async Task OnGetAsync()
    {
        var query = _db.LabTests
            .Include(l => l.Patient)
            .Include(l => l.RequestedByDoctor)
            .AsQueryable();

        var deptId = User.GetDepartmentId();
        if (!User.IsAdmin() && !User.IsLabUser() && deptId.HasValue)
        {
            query = query.Where(l => l.RequestedByDoctor != null && l.RequestedByDoctor.DepartmentId == deptId.Value);
        }

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim().ToLower();
            query = query.Where(l =>
                l.TestName.ToLower().Contains(term) ||
                l.Patient!.FullName.ToLower().Contains(term) ||
                (l.ResultSummary != null && l.ResultSummary.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(Status))
        {
            query = query.Where(l => l.Status == Status);
        }

        if (!string.IsNullOrWhiteSpace(Category))
        {
            query = query.Where(l => l.Category == Category);
        }

        LabTests = await query
            .OrderByDescending(l => l.RequestedAt)
            .ThenByDescending(l => l.Id)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        if (!User.IsAdmin() && !User.IsLabUser())
        {
            return Forbid();
        }

        var test = await _db.LabTests.FindAsync(id);
        if (test is not null)
        {
            _db.LabTests.Remove(test);
            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Lab test '{test.TestName}' deleted.";
        }

        return RedirectToPage();
    }
}
