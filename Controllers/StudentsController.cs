using JwtApiNetCore.Api.Models;
using JwtApiNetCore.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtApiNetCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        public StudentsController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }
        [HttpGet("GetAllStudents")]
        public IActionResult GetallStudent()
        {
            return Ok(_studentRepository.GetAllStudents());
        }
        [HttpGet("GetStudentById/{id}")]
        public IActionResult GetStudentById(int id)
        {
            var studentlist = _studentRepository.GetStudentById(id);
            return Ok(studentlist);
        }
        [HttpPost("AddStudent")]
        public IActionResult AddStudent(Student st)
        {
            _studentRepository.AddStudent(st);
            return Ok("Stundet Added Successfully");
        }
        [HttpPut("UpdateStudent")]
        public IActionResult UpdateStudent(Student st)
        {
            _studentRepository.UpdateStudent(st);
            return Ok("Stundet Updated Successfully");
        }
        [HttpGet("DeleteStudent")]
        public IActionResult DeleteStudent(int id)
        {
            _studentRepository.DeleteStudent(id);
            return Ok("Stundet Deleted Successfully");
        }
    }
}
