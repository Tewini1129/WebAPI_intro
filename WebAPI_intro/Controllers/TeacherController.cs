using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI_intro.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        public IActionResult HaveLecture()
        {
            return Ok("Lecture finished!");
        }

        [HttpGet]
        public IActionResult TeachStudent(Student s)
        {
            Console.WriteLine("I dont Understand!");
            HaveLecture();
            s.KnowledgeLevel += 10;
            if (s.KnowledgeLevel == 10)
            {
                return Ok(s.RespondToLecture);
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult AnswerQuestion(Student s)
        {
            s.KnowledgeLevel += 5;
            return Ok("this is a post?");
        }
    }
}
