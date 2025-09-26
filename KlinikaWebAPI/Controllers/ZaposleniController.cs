using Microsoft.AspNetCore.Mvc;
using KlinikaLibrary;
using KlinikaLibrary.DTOs;

namespace KlinikaWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ZaposleniController : ControllerBase
    {
        // GET /Zaposleni/PreuzmiSveZaposlene
        [HttpGet]
        [Route("PreuzmiSveZaposlene")]
        public IActionResult GetZaposleni()
        {
            try
            {
                return new JsonResult(DataProvider.VratiSveZaposlene());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST /Zaposleni/DodajLekara
        [HttpPost]
        [Route("DodajLekara")]
        public IActionResult AddLekar([FromBody] LekarDetailed lekar)
        {
            try
            {
                DataProvider.DodajLekara(lekar);
                return Ok("Lekar je uspešno dodat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST /Zaposleni/DodajLaboranta
        [HttpPost]
        [Route("DodajLaboranta")]
        public IActionResult AddLaborant([FromBody] LaborantDetailed laborant)
        {
            try
            {
                DataProvider.DodajLaboranta(laborant);
                return Ok("Laborant je uspešno dodat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST /Zaposleni/DodajMedicinskuSestru
        [HttpPost]
        [Route("DodajMedicinskuSestru")]
        public IActionResult AddMedicinskaSestra([FromBody] MedicinskaSestraDetailed sestra)
        {
            try
            {
                DataProvider.DodajMedicinskuSestru(sestra);
                return Ok("Medicinska sestra je uspešno dodata.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST /Zaposleni/DodajAdministratora
        [HttpPost]
        [Route("DodajAdministratora")]
        public IActionResult AddAdministrator([FromBody] AdministratorDetailed admin)
        {
            try
            {
                DataProvider.DodajAdministratora(admin);
                return Ok("Administrator je uspešno dodat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE /Zaposleni/ObrisiZaposlenog/1234567890123
        [HttpDelete]
        [Route("ObrisiZaposlenog/{jmbg}")]
        public IActionResult DeleteZaposleni(string jmbg)
        {
            try
            {
                DataProvider.ObrisiZaposlenog(jmbg);
                return Ok($"Uspešno obrisan zaposleni JMBG: {jmbg}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}