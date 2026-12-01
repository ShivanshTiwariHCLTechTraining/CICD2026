using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CICD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HelloWorldController : ControllerBase
    {
        [HttpGet("Hello")]
        public IActionResult Hello()
        {
            return Ok("Hello world");
        }
    }
}
