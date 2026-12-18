using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.LabTests;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public LabTest LabTest { get; set; } = new();

    public SelectList PatientOptions { get; set; } = default!;
    public SelectList DoctorOptions { get; set; } = default!;

    public static readonly string[] Categories =
    [
        "Hematology",
        "Biochemistry",
        "Microbiology",
        "Imaging",
        "Pathology"
    ];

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

        LabTest.Status = "Pending";
        LabTest.RequestedAt = DateTime.Today;

        _db.LabTests.Add(LabTest);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Lab test '{LabTest.TestName}' ordered successfully.";
        return RedirectToPage("Index");
    }

    private async Task LoadOptionsAsync()
    {
        var patients = await _db.Patients.OrderBy(p => p.FullName).ToListAsync();
        PatientOptions = new SelectList(patients, nameof(Patient.Id), nameof(Patient.FullName));

        var doctorQuery = _db.Doctors.AsQueryable();
        var deptId = User.GetDepartmentId();
        if (!User.IsAdmin() && !User.IsLabUser() && deptId.HasValue)
        {
            doctorQuery = doctorQuery.Where(d => d.DepartmentId == deptId.Value);
        }

        var doctors = await doctorQuery.OrderBy(d => d.FullName).ToListAsync();
        DoctorOptions = new SelectList(doctors, nameof(Doctor.Id), nameof(Doctor.FullName));
    }
}
