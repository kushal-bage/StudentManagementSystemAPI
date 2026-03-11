using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystemAPI.DTOs
{
    public class StudentDTO
    {
        [Required]
        public string Name { get; set; }

        [Range(18, 60)]
        public int Age { get; set; }

        [Required]
        public string Course { get; set; }
    }
}