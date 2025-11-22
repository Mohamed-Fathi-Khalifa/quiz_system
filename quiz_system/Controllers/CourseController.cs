using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using quiz_system.DTOS.Course;
using quiz_system.Models.Enums;

namespace quiz_system.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseServices _courseServices;

        public CourseController(ICourseServices courseServices)
        {
            _courseServices = courseServices;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CourseAddDTO dto)
        {
            var (errorCode, resultDto) = await _courseServices.AddCourseAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Instructor not found." }),
                _ => BadRequest(new { Error = "Failed to add course due to invalid input or server error." })
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var (errorCode, resultDtos) = await _courseServices.GetAllCoursesAsync();
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var (errorCode, resultDto) = await _courseServices.GetCourseByIdAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(resultDto) : NotFound();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] CourseUpdateDTO dto)
        {
            var (errorCode, resultDto) = await _courseServices.UpdateCourseAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Course or Instructor not found." }),
                _ => BadRequest(new { Error = "Failed to update course due to invalid input or server error." })
            };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var errorCode = await _courseServices.DeleteCourseAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(true) : NotFound();
        }
    }
}