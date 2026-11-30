
using Microsoft.AspNetCore.Mvc;
using AWAREX_XSS_Lab.Models;

namespace AWAREX_XSS_Lab.Controllers
{
    [ApiController]
    [Route("api/flag")]
    public class FlagController : ControllerBase
    {
        private const string CorrectFlag =
            "AWAREX{REFLECTED_XSS_WAF_BYPASS}";

        [HttpPost("submit")]
        public IActionResult SubmitFlag([FromBody] FlagRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Flag))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Flag cannot be empty."
                });
            }

            bool isCorrect = string.Equals(
                request.Flag.Trim(),
                CorrectFlag,
                StringComparison.Ordinal
            );

            if (!isCorrect)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Incorrect flag. Try again."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Congratulations! You completed the challenge."
            });
        }
    }
}
