using Microsoft.AspNetCore.Mvc;
using quiz_system.DTOS.Exam;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class ExamController : ControllerBase
    {
        private readonly IExamServices _examServices;

        public ExamController(IExamServices examServices)
        {
            _examServices = examServices;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ExamAddDTO dto)
        {
            var (errorCode, resultDto) = await _examServices.AddExamAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Course or Instructor not found." }),
                _ => BadRequest(new { Error = "Failed to add exam." })
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var (errorCode, resultDtos) = await _examServices.GetAllExamsAsync();
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var (errorCode, resultDto) = await _examServices.GetExamByIdAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(resultDto) : NotFound();
        }

        [HttpGet("ByCourse/{courseId}")]
        public async Task<IActionResult> GetByCourseId(int courseId)
        {
            var (errorCode, resultDtos) = await _examServices.GetExamsByCourseIdAsync(courseId);
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ExamUpdateDTO dto)
        {
            var (errorCode, resultDto) = await _examServices.UpdateExamAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Exam, Course, or Instructor not found." }),
                _ => BadRequest(new { Error = "Failed to update exam." })
            };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var errorCode = await _examServices.DeleteExamAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(true) : NotFound();
        }
    }
}