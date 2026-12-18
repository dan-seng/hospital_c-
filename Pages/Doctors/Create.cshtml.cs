using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Doctors;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Doctor Doctor { get; set; } = new();

    public SelectList DepartmentOptions { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadDepartmentsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync();
            return Page();
        }

        _db.Doctors.Add(Doctor);
        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Doctor '{Doctor.FullName}' added successfully.";
        return RedirectToPage("Index");
    }

    private async Task LoadDepartmentsAsync()
    {
        var departments = await _db.Departments.OrderBy(d => d.Name).ToListAsync();
        DepartmentOptions = new SelectList(departments, nameof(Department.Id), nameof(Department.Name));
    }
}
