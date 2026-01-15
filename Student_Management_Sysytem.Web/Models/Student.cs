using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Student_Management_Sysytem.Web.Models
{
    public class Student
    {
        [Key]
        public int StudentId{ get; set; }
        [DisplayName("Student Name")]
        [Required]
        public string Name { get; set; }
        [DisplayName("Course")]
        [Required]
        public string Course { get; set; }
        [DisplayName("Age")]
        [Required]
        public int Age { get; set; }
    }
}
