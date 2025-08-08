using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Homework.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        [HttpGet] 
        public ActionResult<List<string>> Get()
        {
        
            return Ok(StaticDb.Users);
        }

        [HttpGet("{index}")]
        public ActionResult<string> GetByIndex(int index)
        {
            try
            {

                if (index < 0)
                {

                    return BadRequest("The index has negative value ");
                }

                if (index >= StaticDb.Users.Count)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"There is no one with index {index}");
                }

                if (index == 13)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, "Access to index 13 is forbidden.");
                }

                if (index == 0)
                {
                    return StatusCode(StatusCodes.Status503ServiceUnavailable, "Index 0 is temporarily unavailable.");
                }
                return Ok(StaticDb.Users[index]);

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occured. Please try again later.");
            }
        }
    }
}
