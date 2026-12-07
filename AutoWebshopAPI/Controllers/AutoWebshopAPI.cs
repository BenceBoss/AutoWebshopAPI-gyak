using AutoWebshopAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AutoWebshopAPI.Controllers
{
    [Route("api/alkatresz")]
    [ApiController]
    public class AutoWebshopAPI : ControllerBase
    {
        // GET: api/<AutoWebshopAPI>
        [HttpGet]
        public IActionResult Get()
        {
            AutoShopContext context= new AutoShopContext();
            return Ok(context.Alkatreszs.ToList());
        }
        [HttpGet("kategoria")]
        public IActionResult GetKategoria()
        {
            AutoShopContext context = new AutoShopContext();
            return Ok(context.Kategoria.ToList());
        }

        // GET api/<AutoWebshopAPI>/5
        [HttpGet("{id}")]
        public IActionResult GetAlkatresz(int id)
        {
            AutoShopContext context = new AutoShopContext();
            var alkatresz = (from x in context.Alkatreszs
                             where x.AlkatreszId == id
                             select x).FirstOrDefault();
            if (alkatresz == null)
            {
                return NotFound();
            }
            return Ok(alkatresz);
        }

        [HttpGet("kategoria/{id}")]
        public IActionResult GetKategoria(int id)
        {
            AutoShopContext context = new AutoShopContext();
            var selectedkat=context.Kategoria.FirstOrDefault(x => x.KategoriaId == id);
            if (selectedkat == null) return NotFound("Nincs ilyen kategória!");
            return Ok(selectedkat);
        }

        // POST api/<AutoWebshopAPI>
        [HttpPost]
        public IActionResult PostAlkatresz([FromBody] Alkatresz alkatresz)
        {
            AutoShopContext context = new AutoShopContext();
            if(alkatresz == null)
            {
                return BadRequest("Érvénytelen alkatrész adatok!");
            }
            context.Alkatreszs.Add(alkatresz);
            context.SaveChanges();
            return Ok("Sikeres hozzáadás!");
        }

        // POST api/<AutoWebshopAPI>/5
        [HttpPost("{id}")]
        public IActionResult EditAlkatresz([FromBody] Alkatresz alkatresz, int id)
        {
            AutoShopContext context = new AutoShopContext();
            var alkatreszToUpdate = (from x in context.Alkatreszs
                                     where x.AlkatreszId == id
                                     select x).FirstOrDefault();
            if (alkatreszToUpdate == null)
            {
                return NotFound("Az alkatrész nem található!");
            }
            alkatreszToUpdate.Ar = alkatresz.Ar;
            alkatreszToUpdate.Cikkszam = alkatresz.Cikkszam;
            alkatreszToUpdate.Gyarto = alkatresz.Gyarto;
            alkatreszToUpdate.Nev = alkatresz.Nev;
            alkatreszToUpdate.KategoriaFk = alkatresz.KategoriaFk;
            context.SaveChanges();
            return Ok("Sikeres módosítás!");
        }
        // POST api/<AutoWebshopAPI>/5
        [HttpPost("/kategoria/{id}")]
        public IActionResult EditKategoria([FromBody] Kategoria kategoria, int id)
        {
            AutoShopContext context = new AutoShopContext();
            var kategoriaToUpdate = (from x in context.Kategoria
                                     where x.KategoriaId == id
                                     select x).FirstOrDefault();
            if (kategoriaToUpdate == null)
            {
                return NotFound("A kategória nem található!");
            }
            kategoriaToUpdate.Nev = kategoria.Nev;
            context.SaveChanges();
            return Ok("Sikeres módosítás!");
        }

        // DELETE api/<AutoWebshopAPI>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            AutoShopContext context = new AutoShopContext();
            var alkatresz = (from x in context.Alkatreszs
                             where x.AlkatreszId == id
                             select x).FirstOrDefault();
            if (alkatresz == null)
            {
                return NotFound("Az alkatrész nem található!");
            }
            context.Alkatreszs.Remove(alkatresz);
            context.SaveChanges();
            return Ok("Sikeres törlés!");
        }
    }
}
