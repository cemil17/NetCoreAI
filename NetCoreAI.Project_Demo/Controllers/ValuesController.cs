using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NetCoreAI.Project_Demo.Context;

namespace NetCoreAI.Project_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly ApiContext _context;

        public ValuesController(ApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult List()
        {
            var result = _context.Customers.ToList();
            return Ok(result);

        }
    }
}
