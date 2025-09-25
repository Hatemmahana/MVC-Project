using AutoMapper;
using BLL.DTOS.EmployeeDTOS;
using BLL.Services.Interfaces;
using DAL.Models.EmployeeModule;
using DAL.Repositories.Interfaces;

namespace BLL.Services.Classes
{
    public class EmployeeService(IEmployeeRepo employeeRepo, IMapper mapper) : IEmployeeService
    {
        private readonly IEmployeeRepo _employeeRepo = employeeRepo;
        private readonly IMapper _mapper = mapper;



        

        public IEnumerable<EmployeesDto> GetAllEmployees(bool withTracking = false)
        {
            var Employees = _employeeRepo.GetAll(withTracking);
            //Src => Employee

            //Dest => EmployeesDto
            var EmployeesDto = _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeesDto>>(Employees);

            return EmployeesDto;

        }

        public EmployeeDetailsDto? GetEmployeeById(int id)
        {
            var Employees = _employeeRepo.GetByID(id);
            var EmployeeDetailsDto = _mapper.Map<Employee, EmployeeDetailsDto>(Employees);
            return EmployeeDetailsDto;
        }

        public int CreateEmployee(CreatedEmployeeDto employeeDto)
        {
            var employee = _mapper.Map<CreatedEmployeeDto, Employee>(employeeDto);
            return _employeeRepo.Add(employee);

        }

        public int UpdateEmployee(UpdatedEmployeeDto employeeDto)
        {
            var employee = _mapper.Map<UpdatedEmployeeDto, Employee>(employeeDto);
            return _employeeRepo.Update(employee);

        }

       
        public bool DeleteEmployee(int id)
        {
            var Employee = _employeeRepo.GetByID(id);
            if (Employee is null)
                return false;
            else
            {
                Employee.IsDeleted = true;
                return _employeeRepo.Update(Employee) > 0 ? true : false;
            }

        }

    }
}
