using System.ComponentModel.DataAnnotations;

namespace HospitalMS.Models;

public class LabTest
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Patient is required.")]
    [Display(Name = "Patient")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Display(Name = "Requesting Doctor")]
    public int? RequestedByDoctorId { get; set; }
    public Doctor? RequestedByDoctor { get; set; }

    [Required(ErrorMessage = "Test name is required.")]
    [StringLength(120)]
    [Display(Name = "Test Name")]
    public string TestName { get; set; } = "";

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(50)]
    public string Category { get; set; } = "Hematology";

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Pending";

    [StringLength(500)]
    [Display(Name = "Result Summary")]
    public string? ResultSummary { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    [Display(Name = "Requested Date")]
    public DateTime RequestedAt { get; set; } = DateTime.Today;

    [Display(Name = "Completed Date")]
    public DateTime? CompletedAt { get; set; }
}
