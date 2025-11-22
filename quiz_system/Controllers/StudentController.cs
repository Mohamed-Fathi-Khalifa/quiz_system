using Microsoft.AspNetCore.Mvc;
using quiz_system.DTOS.Student;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentServices _studentServices;

        public StudentController(IStudentServices studentServices)
        {
            _studentServices = studentServices;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] StudentAddDTO studentDto)
        {
            var (errorCode, resultDto) = await _studentServices.AddStudentAsync(studentDto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.InvalidInput => BadRequest(new { Error = "Invalid Input" }),
                _ => StatusCode(500, new { Error = "An unexpected error occurred." })
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var (errorCode, resultDtos) = await _studentServices.GetAllStudentsAsync();
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var (errorCode, resultDto) = await _studentServices.GetStudentByIdAsync(id);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(),
                _ => StatusCode(500, new { Error = "An unexpected error occurred." })
            };
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] StudentUpdateDTO studentDto)
        {
            var (errorCode, resultDto) = await _studentServices.UpdateStudentAsync(studentDto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(),
                ErrorCode.InvalidInput => BadRequest(new { Error = "Invalid Input" }),
                _ => StatusCode(500, new { Error = "An unexpected error occurred." })
            };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var errorCode = await _studentServices.DeleteStudentAsync(id);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(true),
                ErrorCode.NotFound => NotFound(),
                _ => StatusCode(500, new { Error = "An unexpected error occurred." })
            };
        }
    }
}   