using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalMS.Pages.Patients;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Patient Patient { get; set; } = new() { DateOfBirth = DateTime.Today.AddYears(-30) };

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Patient.CreatedAt = DateTime.UtcNow;
        _db.Patients.Add(Patient);
        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Patient '{Patient.FullName}' registered successfully.";
        return RedirectToPage("Index");
    }
}
