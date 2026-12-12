using HitelesitesRemelemMukodniFog.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace HitelesitesRemelemMukodniFog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]



    public class BefizetesController : ControllerBase
    {

        private HitelesitContext _context;

        public BefizetesController(HitelesitContext context) {
            _context = context;
        }

        [HttpGet("GetAll")]


        public IActionResult GetAll()
        {
            try
            {
                var result = _context.Befizetes.ToList();

                return StatusCode(200, result);
            }

            catch (Exception ex) {
                return BadRequest($"Hiba a művelet közben\n{ex.Message}");
            }
        }
    }
}
