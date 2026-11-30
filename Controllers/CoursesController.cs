
using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;
using AWAREX_XSS_Lab.Models;
using AWAREX_XSS_Lab.Services;

namespace AWAREX_XSS_Lab.Controllers
{
    [ApiController]
    [Route("courses")]
    public class CoursesController : ControllerBase
    {
        private readonly SimpleWaf _waf;

        private static readonly List<Course> Courses = new()
        {
            new Course
            {
                Id = 1,
                Code = "BME301",
                Name = "Biomedical Engineering",
                CreditHours = 3
            },
            new Course
            {
                Id = 2,
                Code = "CS201",
                Name = "Programming Fundamentals",
                CreditHours = 3
            },
            new Course
            {
                Id = 3,
                Code = "EE202",
                Name = "Digital Electronics",
                CreditHours = 2
            }
        };

        public CoursesController(SimpleWaf waf)
        {
            _waf = waf;
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string q = "")
        {
            if (_waf.IsBlocked(q))
            {
                return BadRequest("Request blocked by WAF");
            }

            var results = Courses
                .Where(c =>
                    c.Name.Contains(
                        q,
                        StringComparison.OrdinalIgnoreCase) ||
                    c.Code.Contains(
                        q,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            string courseRows = string.Join(
                "",
                results.Select(c => $@"
                    <tr>
                        <td>{c.Id}</td>
                        <td>{HtmlEncoder.Default.Encode(c.Code)}</td>
                        <td>{HtmlEncoder.Default.Encode(c.Name)}</td>
                        <td>{c.CreditHours}</td>
                    </tr>
                ")
            );

            string html = $@"
                <!DOCTYPE html>
                <html lang='en'>
                <head>
                    <meta charset='UTF-8'>
                    <title>AWAREX Course Search</title>
                </head>
                <body>
                    <h1>AWAREX University</h1>

                    <h2>Course Search Results</h2>

                    <p>Search results for: {q}</p>

                    <table border='1'>
                        <tr>
                            <th>ID</th>
                            <th>Code</th>
                            <th>Name</th>
                            <th>Credit Hours</th>
                        </tr>

                        {courseRows}
                    </table>
                </body>
                </html>
            ";

            return Content(html, "text/html");
        }
    }
}
