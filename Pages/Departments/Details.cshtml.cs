using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Departments;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;
    public DetailsModel(AppDbContext db) => _db = db;

    public Department Department { get; set; } = default!;
    public List<User> DepartmentUsers { get; set; } = new();
    public List<Doctor> Doctors { get; set; } = new();
    public List<Appointment> UpcomingAppointments { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var department = await _db.Departments.FirstOrDefaultAsync(d => d.Id == id);
        if (department is null)
        {
            return NotFound();
        }

        Department = department;

        DepartmentUsers = await _db.Users
            .Where(u => u.DepartmentId == id)
            .OrderBy(u => u.FullName)
            .ToListAsync();

        Doctors = await _db.Doctors
            .Where(d => d.DepartmentId == id)
            .OrderBy(d => d.FullName)
            .ToListAsync();

        var doctorIds = Doctors.Select(d => d.Id).ToList();
        var today = DateTime.Today;

        UpcomingAppointments = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => doctorIds.Contains(a.DoctorId) && a.Status == "Scheduled" && a.AppointmentDate >= today)
            .OrderBy(a => a.AppointmentDate)
            .Take(8)
            .ToListAsync();

        return Page();
    }
}
