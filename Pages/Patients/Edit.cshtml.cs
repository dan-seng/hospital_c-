using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalMS.Pages.Patients;

public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Patient Patient { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        if (patient is null)
        {
            TempData["ErrorMessage"] = "Patient not found.";
            return RedirectToPage("Index");
        }

        Patient = patient;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var existing = await _db.Patients.FindAsync(Patient.Id);
        if (existing is null)
        {
            TempData["ErrorMessage"] = "Patient not found.";
            return RedirectToPage("Index");
        }

        existing.FullName = Patient.FullName;
        existing.DateOfBirth = Patient.DateOfBirth;
        existing.Gender = Patient.Gender;
        existing.Phone = Patient.Phone;
        existing.Email = Patient.Email;
        existing.Address = Patient.Address;
        existing.BloodGroup = Patient.BloodGroup;

        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Patient '{existing.FullName}' updated successfully.";
        return RedirectToPage("Index");
    }
}
