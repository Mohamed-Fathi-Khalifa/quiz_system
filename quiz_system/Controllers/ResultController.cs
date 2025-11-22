using Microsoft.AspNetCore.Mvc;
using quiz_system.DTOS.Result;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class ResultController : ControllerBase
    {
        private readonly IResultServices _resultServices;

        public ResultController(IResultServices resultServices)
        {
            _resultServices = resultServices;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ResultAddDTO dto)
        {
            var (errorCode, resultDto) = await _resultServices.AddResultAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.UserNotFound => NotFound(new { Error = "Student not found." }),
                ErrorCode.NotFound => NotFound(new { Error = "Exam or Exam Assignment not found." }),
                ErrorCode.Conflict => Conflict(new { Error = "Result already exists for this assignment." }),
                _ => BadRequest(new { Error = "Failed to submit result." })
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var (errorCode, resultDtos) = await _resultServices.GetAllResultsAsync();
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var (errorCode, resultDto) = await _resultServices.GetResultByIdAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(resultDto) : NotFound();
        }

        [HttpGet("ByStudent/{studentId}")]
        public async Task<IActionResult> GetByStudentId(int studentId)
        {
            var (errorCode, resultDtos) = await _resultServices.GetResultsByStudentIdAsync(studentId);
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : NotFound();
        }

        [HttpGet("ByExam/{examId}")]
        public async Task<IActionResult> GetByExamId(int examId)
        {
            var (errorCode, resultDtos) = await _resultServices.GetResultsByExamIdAsync(examId);
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : NotFound();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ResultUpdateDTO dto)
        {
            var (errorCode, resultDto) = await _resultServices.UpdateResultAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Result not found." }),
                _ => BadRequest(new { Error = "Failed to update result." })
            };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var errorCode = await _resultServices.DeleteResultAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(true) : NotFound();
        }
    }
}