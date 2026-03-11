using AutoMapper;
using StudentManagementSystemAPI.DTOs;
using StudentManagementSystemAPI.Models;

namespace StudentManagementSystemAPI.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<StudentDTO, Student>();
            CreateMap<Student, StudentDTO>();
        }
    }
}