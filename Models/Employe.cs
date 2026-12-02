using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DATA_Performsnce.Models
{
    /// <summary>
    /// Employee model class - maps to TestDB.dbo.Employe table
    /// Used by all 5 data access techniques for performance benchmarking.
    /// Columns: EmpId, EmpName, Email, Phone, Gender, Age, Department, Designation, Salary, JoiningDate
    /// </summary>
    [Table("Employe")]
    public class Employe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmpId { get; set; }

        [StringLength(150)]
        public string EmpName { get; set; }

        [StringLength(150)]
        public string Email { get; set; }

        [StringLength(30)]
        public string Phone { get; set; }

        [StringLength(20)]
        public string Gender { get; set; }

        public int? Age { get; set; }

        [StringLength(100)]
        public string Department { get; set; }

        [StringLength(100)]
        public string Designation { get; set; }

        public decimal? Salary { get; set; }

        public DateTime? JoiningDate { get; set; }
    }
}
