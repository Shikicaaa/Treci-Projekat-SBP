using KlinikaLibrary;
using KlinikaLibrary.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace KlinikaWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OsiguranjeController : ControllerBase
    {
        [HttpGet]
        [Route("PreuzmiSveKuce")]
        public IActionResult GetKuce()
        {
            try
            {
                return new JsonResult(DataProvider.VratiOsiguravajuceKuce());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("DodajKucu")]
        public IActionResult AddKuca([FromBody] string naziv)
        {
            try
            {
                DataProvider.DodajOsiguranje(naziv);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiPolise/{kucaId}")]
        public IActionResult GetPolise(int kucaId)
        {
            try
            {
                return new JsonResult(DataProvider.VratiOsiguranja(kucaId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        [Route("DodajPolisu/{brojKartona}/{kucaId}")]
        public IActionResult AddPolisa(string brojKartona, int kucaId, [FromBody] OsiguranjeView polisa)
        {
            try
            {
                DataProvider.DodajPolisuPacijentu(brojKartona, kucaId, polisa);
                return Ok("Polisa je uspesno dodata pacijentu.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}