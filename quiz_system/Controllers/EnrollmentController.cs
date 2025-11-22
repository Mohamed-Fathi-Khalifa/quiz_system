using Microsoft.AspNetCore.Mvc;
using quiz_system.DTOS.Enrollment;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentServices _enrollmentServices;

        public EnrollmentController(IEnrollmentServices enrollmentServices)
        {
            _enrollmentServices = enrollmentServices;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] EnrollmentAddDTO dto)
        {
            var (errorCode, resultDto) = await _enrollmentServices.AddEnrollmentAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.UserNotFound => NotFound(new { Error = "Student or Course not found." }),
                ErrorCode.NotFound => NotFound(new { Error = "Student or Course not found." }),
                ErrorCode.Conflict => Conflict(new { Error = "Student is already enrolled in this course." }),
                _ => BadRequest(new { Error = "Failed to add enrollment." })
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var (errorCode, resultDtos) = await _enrollmentServices.GetAllEnrollmentsAsync();
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var (errorCode, resultDto) = await _enrollmentServices.GetEnrollmentByIdAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(resultDto) : NotFound();
        }

        [HttpGet("ByStudent/{studentId}")]
        public async Task<IActionResult> GetByStudentId(int studentId)
        {
            var (errorCode, resultDtos) = await _enrollmentServices.GetEnrollmentsByStudentIdAsync(studentId);
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EnrollmentUpdateDTO dto)
        {
            var (errorCode, resultDto) = await _enrollmentServices.UpdateEnrollmentAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Enrollment record not found." }),
                _ => BadRequest(new { Error = "Failed to update enrollment." })
            };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var errorCode = await _enrollmentServices.DeleteEnrollmentAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(true) : NotFound();
        }
    }
}