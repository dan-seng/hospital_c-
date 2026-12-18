using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Admissions;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Admission Admission { get; set; } = new() { AdmissionDate = DateTime.Today };

    public SelectList PatientOptions { get; set; } = default!;
    public SelectList DoctorOptions { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadOptionsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        Admission.Status = "Admitted";
        _db.Admissions.Add(Admission);
        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = "Patient admitted successfully.";
        return RedirectToPage("Index");
    }

    private async Task LoadOptionsAsync()
    {
        PatientOptions = new SelectList(await _db.Patients.OrderBy(p => p.FullName).ToListAsync(), nameof(Patient.Id), nameof(Patient.FullName));

        var doctorQuery = _db.Doctors.AsQueryable();
        var deptId = User.GetDepartmentId();
        if (!User.IsAdmin() && deptId.HasValue)
        {
            doctorQuery = doctorQuery.Where(d => d.DepartmentId == deptId.Value);
        }

        DoctorOptions = new SelectList(await doctorQuery.OrderBy(d => d.FullName).ToListAsync(), nameof(Doctor.Id), nameof(Doctor.FullName));
    }
}
