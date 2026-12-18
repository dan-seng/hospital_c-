using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalMS.Pages.Departments;

public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Department Department { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var dept = await _db.Departments.FindAsync(id);
        if (dept is null)
        {
            TempData["ErrorMessage"] = "Department not found.";
            return RedirectToPage("Index");
        }

        Department = dept;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var existing = await _db.Departments.FindAsync(Department.Id);
        if (existing is null)
        {
            TempData["ErrorMessage"] = "Department not found.";
            return RedirectToPage("Index");
        }

        existing.Name = Department.Name;
        existing.Description = Department.Description;
        existing.Location = Department.Location;

        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Department '{existing.Name}' updated successfully.";
        return RedirectToPage("Index");
    }
}
