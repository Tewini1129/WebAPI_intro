using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI_intro.Controllers
{
    //Urlen för att bli routead hit kommer se ut såhär: 
    //https://localhost:5001/api/student
    [Route("api/[controller]")]
    [ApiController]
    //En controller ärver från en basklass som tillhandahåller grundläggande funktionalitet för att hantera HTTP-förfrågningar och generera HTTP-svar.
    //möjlighet till att skapa upp metoder som kan kommunicer via http.
    
    public class StudentController : ControllerBase
    {
        //kallas för en end point.IActionResult innebär att det går att skicka data via http.
        //denna metoden tar emot ett get anrop
        [HttpGet]
        public IActionResult SayHello()
        {
            return Ok("Hello world!");
        }


        [HttpGet]
        public IActionResult HaveLecture()
        {
            return Ok("Lecture finished!");
        }
    }
}
