using BLL.DTOS.DepartmentDTOS;
using BLL.DTOS.DepartmentDTOS.DepartmentDTOS;
using BLL.DTOS.DepartmentsDTOS;
using BLL.Factory;
using BLL.Services.Interfaces;
using DAL.Repositories.Interfaces;


namespace BLL.Services.Classes
{
    public class DepartmentServices(IDepartmentRepo departmentRepo) : IDepartmentServices
    {
        private readonly IDepartmentRepo _departmentRepo = departmentRepo;

        public IEnumerable<DepartmentDTOS> GetAllDepartment()
        {
            var Dept = _departmentRepo.GetAll();
            return Dept.Select(d => d.ToDepartmentDto());



        }


        public DepartmentDetailsDto? GetDeptById(int id)
        {
            var Dept = _departmentRepo.GetByID(id);
            if (Dept is null) return null;
            //Mapping [Manula Mapping]
            return Dept.ToDepartmentDetailsDto();



        }

        public int AddDepartment(CreatedDepartmentDto departmentDto)
        {
            var dpt = departmentDto.ToEntity();
            return _departmentRepo.Add(dpt);
        }


        public int UpdateDepartment(UpdatedDepartmentDto departmentDto)
        {
            return _departmentRepo.Update(departmentDto.ToEntity());

        }


        public bool RemoveDepartment(int id)
        {
            var dpp = _departmentRepo.GetByID(id);
            if (dpp is null) return false;
            else
            {
                int Ruselt = _departmentRepo.Remove(dpp);
                return Ruselt > 0 ? true : false;
            }
        }








    }
}
