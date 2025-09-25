using System.ComponentModel.DataAnnotations;

namespace BLL.DTOS.EmployeeDTOS
{
    public class EmployeeDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int? Age { get; set; }
        public string? Address { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        //---------------------
        public DateTime? HiringDate { get; set; }

        public string EmpGender { get; set; }
        [Display(Name = "Employee Type")]
        public string EmpType { get; set; }
        //----------------------------
        public int CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
