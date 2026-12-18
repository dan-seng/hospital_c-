using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Billing;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Payment Payment { get; set; } = new() { PaymentDate = DateTime.Today };

    public SelectList PatientOptions { get; set; } = default!;
    public SelectList AdmissionOptions { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadOptionsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Payment.AmountPaid > Payment.TotalAmount)
        {
            ModelState.AddModelError("Payment.AmountPaid", "Amount paid cannot exceed total charge.");
        }

        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        _db.Payments.Add(Payment);
        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = "Billing record saved successfully.";
        return RedirectToPage("Index");
    }

    private async Task LoadOptionsAsync()
    {
        PatientOptions = new SelectList(await _db.Patients.OrderBy(p => p.FullName).ToListAsync(), nameof(Patient.Id), nameof(Patient.FullName));

        var admissions = await _db.Admissions
            .Include(a => a.Patient)
            .OrderByDescending(a => a.AdmissionDate)
            .Select(a => new
            {
                a.Id,
                Label = $"{a.Patient!.FullName} - {a.WardRoom} ({a.AdmissionDate:yyyy-MM-dd})"
            })
            .ToListAsync();

        AdmissionOptions = new SelectList(admissions, "Id", "Label");
    }
}
