using Microsoft.AspNetCore.Mvc;
namespace PZ6WebApplication.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HelloController : Controller
    {
        [HttpGet]
        public string Get()
        {
            return "I am GET EndPoint from Controller class!";
        }

        [HttpPost("post")]
        public string Post([FromQuery] string name)
        {
            return $"I am POST from Controller! Hello {name}!";
        }

        [HttpPut("put/{subject}")]
        public string Put(string subject)
        {
            return $"I am PUT EndPoint from Controller! I will update or create {subject} subject!";
        }

        [HttpDelete("delete/{id:int}")]
        public string Delete(int id)
        {
            return $"I am DELETE EndPoint from Controller! Delete entity with ID = {id}";
        }
    }
}
