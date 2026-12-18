using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Admissions;

public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Admission Admission { get; set; } = new();

    public SelectList PatientOptions { get; set; } = default!;
    public SelectList DoctorOptions { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var admission = await _db.Admissions.FindAsync(id);
        if (admission is null)
        {
            TempData["ErrorMessage"] = "Admission record not found.";
            return RedirectToPage("Index");
        }

        Admission = admission;
        await LoadOptionsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        var existing = await _db.Admissions.FindAsync(Admission.Id);
        if (existing is null)
        {
            TempData["ErrorMessage"] = "Admission record not found.";
            return RedirectToPage("Index");
        }

        existing.PatientId = Admission.PatientId;
        existing.DoctorId = Admission.DoctorId;
        existing.AdmissionDate = Admission.AdmissionDate;
        existing.DischargeDate = Admission.DischargeDate;
        existing.WardRoom = Admission.WardRoom;
        existing.Diagnosis = Admission.Diagnosis;
        existing.Status = Admission.Status;

        if (existing.Status == "Discharged" && existing.DischargeDate is null)
        {
            existing.DischargeDate = DateTime.Today;
        }

        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = "Admission updated successfully.";
        return RedirectToPage("Index");
    }

    private async Task LoadOptionsAsync()
    {
        PatientOptions = new SelectList(await _db.Patients.OrderBy(p => p.FullName).ToListAsync(), nameof(Patient.Id), nameof(Patient.FullName));
        DoctorOptions = new SelectList(await _db.Doctors.OrderBy(d => d.FullName).ToListAsync(), nameof(Doctor.Id), nameof(Doctor.FullName));
    }
}
