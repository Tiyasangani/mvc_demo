using System.ComponentModel.DataAnnotations;

namespace mvc_demo.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Enter name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Enter age")]
        [Range(1, 120)]
        public int Age { get; set; }

        [Required(ErrorMessage = "Enter city")]
        public string City { get; set; }
    }
}
