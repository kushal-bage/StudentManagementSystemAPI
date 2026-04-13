using StudentManagementSystemAPI.DTOs;
using StudentManagementSystemAPI.Models;

namespace StudentManagementSystemAPI.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllStudents();

        Task<Student> GetStudentById(int id);

        Task<Student> AddStudent(Student student);

        Task<Student> UpdateStudent(Student student);

        Task<bool> DeleteStudent(int id);

        Task<List<Student>> GetStudents(int page, int pageSize);

        Task<List<Student>> SearchStudents(string name);

        Task<List<Student>> GetStudentsSorted(string sortBy);

        Task<Student> UpdateStudent(int id, StudentDTO dto);
    }
}