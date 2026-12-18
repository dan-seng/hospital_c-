using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalMS.Models;

public class Payment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Patient is required.")]
    [Display(Name = "Patient")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Display(Name = "Admission (Optional)")]
    public int? AdmissionId { get; set; }
    public Admission? Admission { get; set; }

    [Required(ErrorMessage = "Service description is required.")]
    [StringLength(200)]
    [Display(Name = "Service Description")]
    public string ServiceDescription { get; set; } = "";

    [Required(ErrorMessage = "Total amount is required.")]
    [Range(0.01, 1000000, ErrorMessage = "Total amount must be greater than 0.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Total Charge (ETB)")]
    public decimal TotalAmount { get; set; }

    [Required]
    [Range(0, 1000000, ErrorMessage = "Amount paid cannot be negative.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Amount Paid (ETB)")]
    public decimal AmountPaid { get; set; }

    [Required(ErrorMessage = "Payment date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Payment Date")]
    public DateTime PaymentDate { get; set; } = DateTime.Today;

    [NotMapped]
    public decimal Balance => Math.Max(0, TotalAmount - AmountPaid);

    [NotMapped]
    public string Status =>
        AmountPaid <= 0 ? "Unpaid" :
        AmountPaid >= TotalAmount ? "Paid" : "Partial";
}
