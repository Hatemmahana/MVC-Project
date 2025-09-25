using AutoMapper;
using BLL.DTOS.EmployeeDTOS;
using DAL.Models.EmployeeModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class MappingProfilies:Profile
    {
        public MappingProfilies()
        {
            CreateMap<Employee,EmployeesDto>();
            CreateMap<Employee, EmployeeDetailsDto>()
                .ForMember(dest => dest.EmpGender, options => options.MapFrom(Src => Src.Gender))
                .ForMember(dest => dest.EmpType, options => options.MapFrom(Src => Src.EmployeeTypes));
            CreateMap<CreatedEmployeeDto, Employee>();
            CreateMap<UpdatedEmployeeDto, Employee>();

        }

    }
}
