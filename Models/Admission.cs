using System.ComponentModel.DataAnnotations;

namespace HospitalMS.Models;

public class Admission
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Patient is required.")]
    [Display(Name = "Patient")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Display(Name = "Attending Doctor")]
    public int? DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    [Required(ErrorMessage = "Admission date is required.")]
    [Display(Name = "Admission Date")]
    public DateTime AdmissionDate { get; set; } = DateTime.Today;

    [Display(Name = "Discharge Date")]
    public DateTime? DischargeDate { get; set; }

    [Required(ErrorMessage = "Ward / Room is required.")]
    [StringLength(50)]
    [Display(Name = "Ward / Room")]
    public string WardRoom { get; set; } = "";

    [StringLength(255)]
    public string? Diagnosis { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Admitted";

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
