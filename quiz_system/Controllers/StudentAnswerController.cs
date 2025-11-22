using Microsoft.AspNetCore.Mvc;
using quiz_system.DTOS.StudentAnswer;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class StudentAnswerController : ControllerBase
    {
        private readonly IStudentAnswerServices _studentAnswerServices;

        public StudentAnswerController(IStudentAnswerServices studentAnswerServices)
        {
            _studentAnswerServices = studentAnswerServices;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] StudentAnswerAddDTO dto)
        {
            var (errorCode, resultDto) = await _studentAnswerServices.AddAnswerAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Assignment or Question not found." }),
                ErrorCode.Conflict => Conflict(new { Error = "Answer already exists for this question in this assignment." }),
                _ => BadRequest(new { Error = "Failed to submit answer." })
            };
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var (errorCode, resultDto) = await _studentAnswerServices.GetAnswerByIdAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(resultDto) : NotFound();
        }

        [HttpGet("ByAssignment/{assignmentId}")]
        public async Task<IActionResult> GetByAssignmentId(int assignmentId)
        {
            var (errorCode, resultDtos) = await _studentAnswerServices.GetAnswersByAssignmentIdAsync(assignmentId);
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : NotFound();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] StudentAnswerUpdateDTO dto)
        {
            var (errorCode, resultDto) = await _studentAnswerServices.UpdateAnswerAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Answer not found." }),
                _ => BadRequest(new { Error = "Failed to update answer." })
            };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var errorCode = await _studentAnswerServices.DeleteAnswerAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(true) : NotFound();
        }
    }
}