using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeApplication.Model
{
    [Table("empInfo")]
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }
        public string Ename { get; set; }=string.Empty;
        public string Email { get; set; }=string.Empty;

    }


    [Table("empPassportInfo")]
    public class EmployeePassport
    {
        [Key]
        public int PassportId { get; set; }
        public string PassportNo { get; set; } = string.Empty;

        public DateOnly Expdate { get; set; }
        public int EmpId { get; set; }

    }

    public class EmployeeDetails
    {
        public int EmpId { get; set; }
        public string Ename { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int PassportId { get; set; }
        public string PassportNo { get; set; } = string.Empty;
        public DateOnly Expdate { get; set; }
    }



}
