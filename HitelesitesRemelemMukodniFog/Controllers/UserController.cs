using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HitelesitesRemelemMukodniFog.Models;
using Microsoft.EntityFrameworkCore;
namespace HitelesitesRemelemMukodniFog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles ="Admin")]
    public class UserController : ControllerBase
    {

        private HitelesitContext _context;


        public UserController(HitelesitContext context) {
            _context = context;
        }


        [HttpGet("GetAlluser")]

        public async Task<IActionResult> GetAllUser()
        {
            try
            {
                var list = await _context.Users.ToListAsync();
                return StatusCode(200, list);

            }

            catch (Exception ex) {
                return BadRequest($"Hiba történt a kérés során, bővebben: {ex.Message}");
            }
        }

        [HttpGet("GetById")]


        public async Task<IActionResult> GetById(int id) {
            try
            {
                var theOne =await _context.Users.FirstOrDefaultAsync(user => user.Id==id);

                if (theOne is null) {
                    return NotFound("Nincsen ilyen id-jú felhasználó");
                }

                else
                {
                    return StatusCode(200, new { Message = "Sikeres találat", Obj = theOne });

                }

            }


            catch (Exception ex) {
                return BadRequest($"Hiba történt a kérés során, bővebben: {ex.Message}");
                
            }
                
        }

        [HttpPost("PostUser")]


        public async Task<IActionResult> PostUser(User user)
        {
            try
            {
                _context.ChangeTracker.Clear();

                await _context.Users.AddAsync(user);

                await _context.SaveChangesAsync();

                return StatusCode(200, new { Message = "Sikeres post történt", Obj = user });
                    
            }

            catch (Exception ex) {
                return StatusCode(400, $"Hiba történt a kérés során, bővebben: {ex.Message}");
            }
        
        }


        [HttpPut("PutUser")]
        public async Task<IActionResult> PutUser(User user) {
            try
            {
                var toUpdate = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == user.Id);

                if (toUpdate is null) {
                    return NotFound("Nincs ilyen azonosítójú felhasználó");
                }

                else
                {
                    _context.Users.Update(user); //Updatet ugyebár nem lehet késleltetni.
                    _context.SaveChanges();

                    return StatusCode(200, new { Message = "Sikeres put történt", Obj = user });
                }
            }


            catch (Exception ex) {
                return StatusCode(400, $"Hiba történt a módosítás során, bővebben: {ex.Message}");
            }
        
        }

        [HttpDelete("DeleteUser")]

        public async Task<IActionResult> DeleteUser(int id) {
            try
            {
                var toDelete = await _context.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Id == id);

                if (toDelete is null) {
                    return NotFound("Nincs ilyen azonosítójú felhasználó");
                }

                else
                {
                    _context.Users.Remove(toDelete);

                    await _context.SaveChangesAsync();


                    return StatusCode(200, new { Message = "Sikeres törlés történt", Obj=toDelete });

                }

            }

            catch (Exception ex) {
                return BadRequest($"Hiba történt a kérés során, bővebben: {ex.Message}");
            }
        }
    }
}
