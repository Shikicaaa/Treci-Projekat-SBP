using Microsoft.AspNetCore.Mvc;
using KlinikaLibrary;
using KlinikaLibrary.DTOs;
using KlinikaLibrary.Entiteti;
using System;

namespace KlinikaWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TerminController : ControllerBase
    {
        [HttpGet]
        [Route("PreuzmiSveTermine")]
        public IActionResult GetTermini()
        {
            try
            {
                return new JsonResult(DataProvider.VratiTermine());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("ZakaziTermin")]
        public IActionResult ScheduleTermin([FromBody] TerminDetailed t)
        {
            try
            {
                Pacijent p = DataProvider.VratiP(t.Pacijent.BrojKartona);
                Lekar l = DataProvider.GetLekar(t.Lekar.JMBG);
                Odeljenje o = DataProvider.VratiOdeljenjePoNazivu(t.Odeljenje.Naziv);

                DataProvider.ZakaziTermin(new Termin("Zakazan", t.Datum, l, p, o));
                return Ok("Uspesno zakazan termin!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("OtkaziTermin/{id}")]
        public IActionResult CancelTermin(int id)
        {
            try
            {
                DataProvider.ObrisiTermin(id);
                return Ok("Uspesno otkazan termin!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}