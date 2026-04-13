using Microsoft.EntityFrameworkCore;
using StudentManagementSystemAPI.Data;
using StudentManagementSystemAPI.DTOs;
using StudentManagementSystemAPI.Models;
using StudentManagementSystemAPI.Repositories.Interfaces;

namespace StudentManagementSystemAPI.Repositories.Implementations
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetAllStudents()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student> GetStudentById(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task<Student> AddStudent(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student> UpdateStudent(Student student)
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<bool> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return false;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Student>> GetStudents(int page, int pageSize)
        {
            return await _context.Students
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<Student>> SearchStudents(string name)
        {
            return await _context.Students
                .Where(s => s.Name.Contains(name))
                .ToListAsync();
        }

        public async Task<List<Student>> GetStudentsSorted(string sortBy)
        {
            var query = _context.Students.AsQueryable();

            if (!string.IsNullOrEmpty(sortBy))
            {
                if (sortBy.ToLower() == "name")
                {
                    query = query.OrderBy(s => s.Name);
                }
                else if (sortBy.ToLower() == "age")
                {
                    query = query.OrderBy(s => s.Age);
                }
            }

            return await query.ToListAsync();
        }

        public async Task<Student> UpdateStudent(int id, StudentDTO dto)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return null;

            student.Name = dto.Name;
            student.Age = dto.Age;
            student.Course = dto.Course;

            await _context.SaveChangesAsync();

            return student;
        }
    }
}