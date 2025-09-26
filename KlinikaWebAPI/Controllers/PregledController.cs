using Microsoft.AspNetCore.Mvc;
using KlinikaLibrary;
using KlinikaLibrary.Entiteti;

namespace KlinikaWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PregledController : ControllerBase
    {
        [HttpGet]
        [Route("VratiPregledeZaPacijenta/{brojKartona}")]
        public IActionResult GetPreglediPacijenta(string brojKartona)
        {
            try
            {
                return new JsonResult(DataProvider.VratiPregledePacijenta(brojKartona));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        [Route("ObaviPregled/{terminId}")]
        public IActionResult PerformPregled(int terminId, [FromBody] Pregled pregled)
        {
            try
            {
                DataProvider.ObaviPregled(terminId, pregled);
                return Ok("Pregled je uspešno obavljen.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("ObaviAnalizu/{pregledId}")]
        public IActionResult PerformAnalizu(int pregledId, [FromBody] LaboratorijskaAnaliza analiza)
        {
            try
            {
                DataProvider.ObaviAnalizu(pregledId, analiza);
                return Ok("Analiza je uspešno obavljena.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}