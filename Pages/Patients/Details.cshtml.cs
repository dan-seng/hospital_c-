using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Patients;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;
    public DetailsModel(AppDbContext db) => _db = db;

    public Patient Patient { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var patient = await _db.Patients
            .Include(p => p.Appointments).ThenInclude(a => a.Doctor)
            .Include(p => p.Admissions).ThenInclude(ad => ad.Doctor)
            .Include(p => p.Payments)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (patient is null)
        {
            TempData["ErrorMessage"] = "Patient not found.";
            return RedirectToPage("Index");
        }

        Patient = patient;
        return Page();
    }
}
