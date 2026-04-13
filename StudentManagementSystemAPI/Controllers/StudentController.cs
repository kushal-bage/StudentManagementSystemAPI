using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystemAPI.DTOs;
using StudentManagementSystemAPI.Helpers;
using StudentManagementSystemAPI.Models;
using StudentManagementSystemAPI.Repositories.Interfaces;

namespace StudentManagementSystemAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        

        private readonly IStudentRepository _repo;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentController> _logger;

        //public StudentController(IStudentRepository repo)
        //{
        //    _repo = repo;
        //}

        //public StudentController(IStudentRepository repo, IMapper mapper)
        //{
        //    _repo = repo;
        //    _mapper = mapper;
        //}
       

        public StudentController(IStudentRepository repo, IMapper mapper, ILogger<StudentController> logger)
        {
            _repo = repo;
            _mapper = mapper;
            _logger = logger;
        }

        [Authorize(Roles ="Admin,User")]

        //[HttpGet("all")]
        //public async Task<IActionResult> GetAllStudents()
        //{
        //    //var x = 10;
        //    //var y = 0;
        //    //var z = x / y;


        //    var students = await _repo.GetAllStudents();
        //    return Ok(students);
        //}

       

        //[HttpPost]
        //public async Task<IActionResult> AddStudent(Student student)
        //{
        //    var result = await _repo.AddStudent(student);
        //    return Ok(result);
        //}
        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> AddStudent(StudentDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            //var student = new Student
            //{
            //    Name = dto.Name,
            //    Age = dto.Age,
            //    Course = dto.Course
            //};

            var student = _mapper.Map<Student>(dto);

            var result = await _repo.AddStudent(student);

            //return Ok(result);

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Student created successfully",
                Data = result
            });
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetStudents(int page = 1, int pageSize = 5)
        {
            var students = await _repo.GetStudents(page, pageSize);

            return Ok(students);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchStudents(string name)
        {
            var students = await _repo.SearchStudents(name);

            return Ok(students);
        }

        [HttpGet("sorted")]
        public async Task<IActionResult> GetStudentsSorted(string sort)
        {
            var students = await _repo.GetStudentsSorted(sort);

            return Ok(students);
        }

        //private readonly ILogger<StudentController> _logger;

        //public StudentController(IStudentRepository repo, IMapper mapper, ILogger<StudentController> logger)
        //{
        //    _repo = repo;
        //    _mapper = mapper;
        //    _logger = logger;
        //}

        [HttpGet("allOne")]
        public async Task<IActionResult> GetAllStudents()
        {
            _logger.LogInformation("Fetching all students");


            var students = await _repo.GetAllStudents();

            return Ok(students);


        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var result = await _repo.DeleteStudent(id);

            return Ok(new
            {
                success = true,
                message = "Student deleted successfully"
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, StudentDTO dto)
        {
            var result = await _repo.UpdateStudent(id, dto);

            return Ok(new
            {
                success = true,
                message = "Student updated successfully",
                data = result
            });
        }
    }
}