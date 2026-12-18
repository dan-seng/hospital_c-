using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Billing;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Payment> Payments { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        var query = _db.Payments
            .Include(p => p.Patient)
            .Include(p => p.Admission)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim().ToLower();
            query = query.Where(p =>
                p.Patient!.FullName.ToLower().Contains(term) ||
                p.ServiceDescription.ToLower().Contains(term));
        }

        Payments = await query
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var payment = await _db.Payments.FindAsync(id);
        if (payment is not null)
        {
            _db.Payments.Remove(payment);
            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Billing record deleted.";
        }
        return RedirectToPage();
    }
}
