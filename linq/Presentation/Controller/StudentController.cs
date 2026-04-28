using linq.Application.DTOs;
using linq.Application.Exceptions;
using linq.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace linq.Presentation.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Add(StudentDto dto)
        {
            try
            {
                _service.AddStudent(dto);
                return Ok("Student Added");
            }
            catch (DuplicateEmailException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentDetails(int id)
        {
            var result = _service.GetStudentDetails(id);
            if (result == null)
                return NotFound(new { error = "Student not found" });
            return Ok(result);
        }
    }
}
