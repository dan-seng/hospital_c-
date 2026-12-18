using System.ComponentModel.DataAnnotations;

namespace HospitalMS.Models;

public class User
{
    public int Id { get; set;}

    [Required, StringLength(50)]
    public string Username { get; set;}= "";

    [Required]
    public string PasswordHash {get; set;}= "";

    [StringLength(100)]
    public string FullName { get; set; } = "";

    [StringLength(30)]
    public string Role { get; set; } = AppRoles.Receptionist;

    [Display(Name = "Department")]
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }

}