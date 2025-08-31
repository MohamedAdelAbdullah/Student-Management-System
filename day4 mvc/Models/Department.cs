using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace day4_mvc.Models
{
    public class Department
    {
        [Key]
        [DisplayName("Department Id")]
        public int DeptId { get; set; }


        [DisplayName("Department Name")]
        public string DeptName { get; set; }
      
        public virtual ICollection<Student> Employees { get; set; } = new HashSet<Student>();
    }
}
