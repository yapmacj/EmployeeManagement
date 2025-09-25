// Models/Employee.cs
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class TBLanasayfa
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        [StringLength(100)]
        public string Unit { get; set; }
        
        [StringLength(15)]
        public string Phone { get; set; }
        
        [StringLength(15)]
        public string DecPhone { get; set; }
        
        [StringLength(15)]
        public string Fax { get; set; }
        
        [StringLength(15)]
        public string GSM { get; set; }
    }
}
