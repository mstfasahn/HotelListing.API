using HotelListing.Api.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HotelListing.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //Program.cs'deki default authentication tipinden farklý bir auth. tipi kullanacaksak bu þekilde bir yaklaþým uygularýz.
    [Authorize(AuthenticationSchemes =AuthenticationDefaults.ApiKeyScheme)]
    public class ApiKey : ControllerBase
    {
        // GET: api/<ApiKey>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ApiKey>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ApiKey>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ApiKey>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ApiKey>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
