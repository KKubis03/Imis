using System.Globalization;
using Imis.Data.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DictionaryController : Controller
    {
        [HttpGet("days-of-week")]
        public ActionResult<IEnumerable<DayOfTheWeekDto>> GetDaysOfWeek()
        {
            var days = Enum.GetValues(typeof(DayOfWeek))
                .Cast<DayOfWeek>()
                .Select(day => new DayOfTheWeekDto
                {
                    DayOfTheWeek = (int)day,
                    DayOfTheWeekLabel = CultureInfo.CurrentCulture.DateTimeFormat.GetDayName((DayOfWeek)day)

                })
                .ToList();

            var sortedDays = days.OrderBy(day => day.DayOfTheWeek == 0 ? 7 : day.DayOfTheWeek).ToList();

            return Ok(sortedDays);
        }
    }
}
