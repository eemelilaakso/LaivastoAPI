using LaivastoAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LaivastoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LaivaController : ControllerBase
    {
        private readonly LaivaDbContext db = new();

        // GET: api/Laiva
        [HttpGet]
        public IActionResult GetLaivas()
        {
            var laivas = db.Laivas.ToList();
            return Ok(laivas);
        }

        // POST: api/Laiva
        [HttpPost]
        public ActionResult AddLaiva([FromBody] Laiva newLaiva)
        {
            db.Laivas.Add(newLaiva);
            db.SaveChanges();
            return Ok("Laiva added successfully");
        }

        // DELETE: api/Laiva/{id} 
        [HttpDelete("{id}")]
        public ActionResult DeleteLaiva(int id)
        {
            Laiva? laiva = db.Laivas.Find(id);
            if (laiva != null)
            {
                db.Laivas.Remove(laiva);
                db.SaveChanges();
                return Ok("Laiva deleted successfully");
            }
            else
            {
                return NotFound("Laiva with id " + id + " not found");
            }
        }
        

    }
}
