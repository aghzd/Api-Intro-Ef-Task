using System.ComponentModel.DataAnnotations;

namespace Api_Start_EF_Task.DTOs.Student
{
    public class StudentCreateDto
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Adress { get; set; }
        [Required]
        public int Age { get; set; }
    }
}
