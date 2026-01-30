using Imis.Data.Models.Dtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceStatusController : Controller
    {
        protected readonly InvoiceStatusService _invoiceStatusService;
        public InvoiceStatusController(InvoiceStatusService invoiceStatusService)
        {
            _invoiceStatusService = invoiceStatusService;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetInvoiceStatusById(int id)
        {
            try
            {
                var status = await _invoiceStatusService.GetByIdAsync(id);
                return Ok(status);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet]
        public async Task<ActionResult> GetAllInvoiceStatuses([FromQuery] string? search)
        {
            var statuses = await _invoiceStatusService.GetAllAsync(search);
            return Ok(statuses);
        }
        [HttpPost]
        public async Task<ActionResult> CreateInvoiceStatus([FromBody] NewInvoiceStatusDto newInvoiceStatusDto)
        {
            try
            {
                var createdStatus = await _invoiceStatusService.CreateAsync(newInvoiceStatusDto);
                return Ok(createdStatus);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateInvoiceStatus([FromBody] InvoiceStatusDto invoiceStatusDto)
        {
            try
            {
                var updatedStatus = await _invoiceStatusService.UpdateAsync(invoiceStatusDto);
                return Ok(updatedStatus);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteInvoiceStatus(int id)
        {
            try
            {
                var result = await _invoiceStatusService.DeleteAsync(id);
                if (result)
                {
                    return Ok();
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
