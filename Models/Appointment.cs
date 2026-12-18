using System.ComponentModel.DataAnnotations;

namespace HospitalMS.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Patient is required.")]
    [Display(Name = "Patient")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Required(ErrorMessage = "Doctor is required.")]
    [Display(Name = "Doctor")]
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    [Required(ErrorMessage = "Appointment date and time is required.")]
    [Display(Name = "Appointment Date")]
    public DateTime AppointmentDate { get; set; } = DateTime.Today.AddHours(9);

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Scheduled";

    [StringLength(255)]
    public string? Reason { get; set; }
}
