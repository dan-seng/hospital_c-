using System.ComponentModel.DataAnnotations;

namespace HospitalMS.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Department name is required."), StringLength(100)]
        public string Name { get; set; } = "";

        [StringLength(255)]
        public string? Description { get; set; } = "";

        [StringLength(100)]
        public string? Location { get; set; } = "";

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}