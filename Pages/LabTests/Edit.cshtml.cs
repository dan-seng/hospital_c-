using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.LabTests;

public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public LabTest LabTest { get; set; } = default!;

    public string PatientName { get; set; } = "";
    public string DoctorName { get; set; } = "";

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var test = await _db.LabTests
            .Include(l => l.Patient)
            .Include(l => l.RequestedByDoctor)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (test is null)
        {
            return NotFound();
        }

        LabTest = test;
        PatientName = test.Patient?.FullName ?? "";
        DoctorName = test.RequestedByDoctor?.FullName ?? "Walk-in / Lab";
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var existing = await _db.LabTests.FindAsync(LabTest.Id);
        if (existing is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        existing.TestName = LabTest.TestName;
        existing.Category = LabTest.Category;
        existing.Status = LabTest.Status;
        existing.ResultSummary = LabTest.ResultSummary;
        existing.Notes = LabTest.Notes;
        existing.CompletedAt = LabTest.Status == "Completed"
            ? (existing.CompletedAt ?? DateTime.Today)
            : null;

        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Lab test '{existing.TestName}' updated.";
        return RedirectToPage("Index");
    }
}
