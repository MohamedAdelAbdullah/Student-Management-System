using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace day4_mvc.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name Is Required")]
        [MinLength(3, ErrorMessage = "Name Min Length Is 3")]
        [MaxLength(50, ErrorMessage = "Name Max Length Is 50")]
        [DisplayName("Student Name")] // Name For UI
        //[Column("Any Name")] // Name In DataBase
        public string Name { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
  
        [ForeignKey(nameof(Department))]
        
        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; }
    }
}