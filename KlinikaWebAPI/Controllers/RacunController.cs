using Microsoft.AspNetCore.Mvc;
using KlinikaLibrary;

namespace KlinikaWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RacunController : ControllerBase
    {
        [HttpGet]
        [Route("PreuzmiSveRacune")]
        public IActionResult GetRacuni()
        {
            try
            {
                return new JsonResult(DataProvider.VratiSveRacune());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiDetaljeRacuna/{id}")]
        public IActionResult GetRacunDetails(int id)
        {
            try
            {
                return new JsonResult(DataProvider.VratiDetaljniRacun(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiRacun/{id}")]
        public IActionResult DeleteRacun(int id)
        {
            try
            {
                DataProvider.ObrisiRacun(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}