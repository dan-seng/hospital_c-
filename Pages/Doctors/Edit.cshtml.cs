using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Doctors;

public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Doctor Doctor { get; set; } = new();

    public SelectList DepartmentOptions { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var doctor = await _db.Doctors.FindAsync(id);
        if (doctor is null)
        {
            TempData["ErrorMessage"] = "Doctor not found.";
            return RedirectToPage("Index");
        }

        Doctor = doctor;
        await LoadDepartmentsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync();
            return Page();
        }

        var existing = await _db.Doctors.FindAsync(Doctor.Id);
        if (existing is null)
        {
            TempData["ErrorMessage"] = "Doctor not found.";
            return RedirectToPage("Index");
        }

        existing.FullName = Doctor.FullName;
        existing.Specialization = Doctor.Specialization;
        existing.DepartmentId = Doctor.DepartmentId;
        existing.Phone = Doctor.Phone;
        existing.Email = Doctor.Email;

        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Doctor '{existing.FullName}' updated successfully.";
        return RedirectToPage("Index");
    }

    private async Task LoadDepartmentsAsync()
    {
        var departments = await _db.Departments.OrderBy(d => d.Name).ToListAsync();
        DepartmentOptions = new SelectList(departments, nameof(Department.Id), nameof(Department.Name));
    }
}
