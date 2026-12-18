using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Billing;

public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Payment Payment { get; set; } = new();

    public SelectList PatientOptions { get; set; } = default!;
    public SelectList AdmissionOptions { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var payment = await _db.Payments.FindAsync(id);
        if (payment is null)
        {
            TempData["ErrorMessage"] = "Billing record not found.";
            return RedirectToPage("Index");
        }

        Payment = payment;
        await LoadOptionsAsync();
        return Page();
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

        var existing = await _db.Payments.FindAsync(Payment.Id);
        if (existing is null)
        {
            TempData["ErrorMessage"] = "Billing record not found.";
            return RedirectToPage("Index");
        }

        existing.PatientId = Payment.PatientId;
        existing.AdmissionId = Payment.AdmissionId;
        existing.ServiceDescription = Payment.ServiceDescription;
        existing.TotalAmount = Payment.TotalAmount;
        existing.AmountPaid = Payment.AmountPaid;
        existing.PaymentDate = Payment.PaymentDate;

        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = "Billing record updated successfully.";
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
