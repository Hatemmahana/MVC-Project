

namespace DAL.Models.EmployeeModule
{
    public class Employee:Base
    {
        public string Name { get; set; } = null!;
        public int Age { get; set; }
        public string? Address { get; set; } = null!;
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public string? Email { get; set; } = null!;
        public string? PhoneNumber { get; set; } = null!;
        public DateTime? HiringDate { get; set; }

        public Gender Gender { get; set; }
        public EmployeeTypes EmployeeTypes { get; set; }




    }
}
