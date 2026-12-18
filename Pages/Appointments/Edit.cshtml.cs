using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Appointments;

public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Appointment Appointment { get; set; } = new();

    public SelectList PatientOptions { get; set; } = default!;
    public SelectList DoctorOptions { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var appt = await _db.Appointments.FindAsync(id);
        if (appt is null)
        {
            TempData["ErrorMessage"] = "Appointment not found.";
            return RedirectToPage("Index");
        }

        Appointment = appt;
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

        var existing = await _db.Appointments.FindAsync(Appointment.Id);
        if (existing is null)
        {
            TempData["ErrorMessage"] = "Appointment not found.";
            return RedirectToPage("Index");
        }

        existing.PatientId = Appointment.PatientId;
        existing.DoctorId = Appointment.DoctorId;
        existing.AppointmentDate = Appointment.AppointmentDate;
        existing.Status = Appointment.Status;
        existing.Reason = Appointment.Reason;

        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = "Appointment updated successfully.";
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
