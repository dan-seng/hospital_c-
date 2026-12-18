using System.ComponentModel.DataAnnotations;

namespace HospitalMS.Models;

public class Doctor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Doctor name is required.")]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Specialization is required.")]
    [StringLength(100)]
    public string Specialization { get; set; } = "";

    [Required(ErrorMessage = "Phone number is required.")]
    [StringLength(30)]
    [Phone]
    public string Phone { get; set; } = "";

    [StringLength(100)]
    [EmailAddress]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Department is required.")]
    [Display(Name = "Department")]
    public int DepartmentId { get; set; }

    public Department? Department { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
}
