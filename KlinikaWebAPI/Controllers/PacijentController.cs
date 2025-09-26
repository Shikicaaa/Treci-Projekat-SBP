using KlinikaLibrary;
using KlinikaLibrary.DTOs;
using KlinikaLibrary.Entiteti;
using Microsoft.AspNetCore.Mvc;

namespace KlinikaWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PacijentController : ControllerBase
    {
        // GET /Pacijent/PreuzmiSvePacijente
        [HttpGet]
        [Route("PreuzmiSvePacijente")]
        public IActionResult GetPacijenti()
        {
            try
            {
                return new JsonResult(DataProvider.VratiSvePacijente());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET /Pacijent/PreuzmiPacijenta/P001
        [HttpGet]
        [Route("PreuzmiPacijenta/{brojKartona}")]
        public IActionResult GetPacijent(string brojKartona)
        {
            try
            {
                return new JsonResult(DataProvider.VratiPacijenta(brojKartona));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST /Pacijent/DodajPacijenta
        [HttpPost]
        [Route("DodajPacijenta")]
        public IActionResult AddPacijent([FromBody] PacijentDetailed p)
        {
            try
            {
                Lekar izabrani = DataProvider.GetLekar(p.IzabraniLekarJMBG);
                DataProvider.DodajPacijenta(p.BrojKartona, p.Ime, p.Prezime, p.Pol, p.Adresa, p.DatumRodjenja, p.KontaktTelefon, p.Email, p.BrojRFZO, p.ImaRFZO, izabrani);
                return Ok("Pacijent je uspesno dodat.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE /Pacijent/ObrisiPacijenta/P001
        [HttpDelete]
        [Route("ObrisiPacijenta/{brojKartona}")]
        public IActionResult DeletePacijent(string brojKartona)
        {
            try
            {
                DataProvider.ObrisiPacijenta(brojKartona);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT /Pacijent/IzmeniPacijenta/P001
        [HttpPut]
        [Route("IzmeniPacijenta/{brojKartona}")]
        public IActionResult UpdatePacijent(string brojKartona, [FromBody] PacijentDetailed p)
        {
            try
            {
                Lekar l = DataProvider.GetLekar(p.IzabraniLekarJMBG);
                DataProvider.IzmeniPacijenta(brojKartona, p.Adresa, p.KontaktTelefon, p.Email, l);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}