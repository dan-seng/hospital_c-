using System.ComponentModel.DataAnnotations;

namespace HospitalMS.Models;

public class Patient
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Date of birth is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime DateOfBirth { get; set; }

    [Required(ErrorMessage = "Gender is required.")]
    [StringLength(20)]
    public string Gender { get; set; } = "";

    [Required(ErrorMessage = "Phone number is required.")]
    [StringLength(30)]
    [Phone]
    public string Phone { get; set; } = "";

    [StringLength(100)]
    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }

    [StringLength(10)]
    [Display(Name = "Blood Group")]
    public string? BloodGroup { get; set; }

    [Display(Name = "Registered On")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
