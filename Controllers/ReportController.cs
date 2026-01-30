using Imis.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : Controller
    {
        protected readonly DoctorScheduleService _doctorScheduleService;
        public ReportController(DoctorScheduleService doctorservice)
        {
            _doctorScheduleService = doctorservice;
        }
        [HttpGet("pdf")]
        public async Task<IActionResult> GetPdf([FromQuery] string? search)
        {
            // 1. Pobierz dane
            var schedules = await _doctorScheduleService.GetAllAsync(search);
                

            // 2. Ustaw licencję (wymagane raz, może być tutaj)
            QuestPDF.Settings.License = LicenseType.Community;

            // 3. Stwórz PDF w locie
            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(20);

                    // Nagłówek
                    page.Header().Text("Harmonogram Pracy").FontSize(20).SemiBold();

                    // Treść - prosta lista
                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        foreach (var s in schedules)
                        {
                            col.Item().Text($"{s.DayOfTheWeek}: {s.StartTime} - {s.EndTime}");
                        }
                    });
                });
            }).GeneratePdf();

            // 4. Zwróć plik do przeglądarki
            return File(pdfBytes, "application/pdf", "export.pdf");
        }
    }
}
