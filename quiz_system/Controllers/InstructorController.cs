using Microsoft.AspNetCore.Mvc;
using quiz_system.DTOS.Instructor;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class InstructorController : ControllerBase
    {
        private readonly IInstructorServices _instructorServices;

        public InstructorController(IInstructorServices instructorServices)
        {
            _instructorServices = instructorServices;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] InstructorAddDTO instructorDto)
        {
            var (errorCode, resultDto) = await _instructorServices.AddInstructorAsync(instructorDto);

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
            var (errorCode, resultDtos) = await _instructorServices.GetAllInstructorsAsync();
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var (errorCode, resultDto) = await _instructorServices.GetInstructorByIdAsync(id);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(),
                _ => StatusCode(500, new { Error = "An unexpected error occurred." })
            };
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] InstructorUpdateDTO instructorDto)
        {
            var (errorCode, resultDto) = await _instructorServices.UpdateInstructorAsync(instructorDto);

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
            var errorCode = await _instructorServices.DeleteInstructorAsync(id);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(true),
                ErrorCode.NotFound => NotFound(),
                _ => StatusCode(500, new { Error = "An unexpected error occurred." })
            };
        }
    }
}