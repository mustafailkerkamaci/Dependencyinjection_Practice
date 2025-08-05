using DependencyInjection.Services;
using Microsoft.AspNetCore.Mvc;

namespace DependencyInjection.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class ClassRoomController : ControllerBase
    {
        private readonly ITeacherService _teacherService;

        public ClassRoomController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [HttpGet("teacherinfo")]
        public IActionResult GetTeacherInfo()
        {
            string info = _teacherService.GetInfo();
            return Ok(info);
        }
    }
}
