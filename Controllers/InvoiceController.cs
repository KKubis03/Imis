using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : Controller
    {
        protected readonly InvoiceService _invoiceService;
        public InvoiceController(InvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        // Get invoice by ID
        [HttpGet("{id}")]
        public async Task<ActionResult> GetInvoiceById(int id)
        {
            try
            {
                var invoice = await _invoiceService.GetByIdAsync(id);
                if (invoice == null)
                {
                    return NotFound();
                }
                return Ok(invoice);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Get all invoices with optional search
        [HttpGet]
        public async Task<ActionResult> GetAllInvoices([FromQuery] string? searchInput)
        {
            try
            {
                var invoices = await _invoiceService.GetAllAsync(searchInput);
                return Ok(invoices);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Get invoice ID by appointment ID
        [HttpGet("get-id-by-appointment")]
        public async Task<ActionResult> GetInvoiceIdByAppointmentId([FromQuery] int appointmentId)
        {
            try
            {
                var invoiceId = await _invoiceService.GetInvoiceIdByAppointmentId(appointmentId);
                return Ok(invoiceId);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Create a new invoice
        [HttpPost]
        public async Task<ActionResult> CreateInvoice([FromBody] NewInvoiceDto newInvoiceDto)
        {
            try
            {
                var createdInvoice = await _invoiceService.CreateAsync(newInvoiceDto);
                return Ok(createdInvoice);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Create invoice from appointment ID
        [HttpPost("create-by-appointment")]
        public async Task<ActionResult> CreateInvoiceFromAppointment([FromBody] NewInvoiceByAppointmentId newInvoiceDto)
        {
            try
            {
                var createdInvoice = await _invoiceService.CreateInvoiceFromAppointmentAsync(newInvoiceDto);
                return Ok(createdInvoice);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Update an existing invoice
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateInvoice(int id, [FromBody] EditInvoiceDto editInvoiceDto)
        {
            try
            {
                if (id != editInvoiceDto.Id)
                {
                    return BadRequest("ID mismatch");
                }
                var updatedInvoice = await _invoiceService.UpdateAsync(editInvoiceDto);
                return Ok(updatedInvoice);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Update invoice items
        [HttpPut("{id}/items")]
        public async Task<IActionResult> UpdateItems(int id, [FromBody] List<NewInvoiceItemDto> items)
        {
            try
            {
                var updatedInvoice = await _invoiceService.UpdateInvoiceItemsAsync(id, items);
                return Ok(updatedInvoice);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message); // Status 409 jeśli to nie Draft
            }
        }

        // Update invoice buyer information
        [HttpPut("{invoiceId}/buyer-info")]
        public async Task<IActionResult> UpdateBuyerInfo(int invoiceId, [FromBody] EditInvoiceBuyerDto invoiceBuyerDto)
        {
            try
            {
                var updatedInvoice = await _invoiceService.UpdateInvoiceBuyerDetailsAsync(invoiceId, invoiceBuyerDto);
                return Ok(updatedInvoice);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message); // Status 409 jeśli to nie Draft
            }
        }

        // Delete an invoice
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteInvoice(int id)
        {
            try
            {
                var result = await _invoiceService.DeleteAsync(id);
                if (!result)
                {
                    return NotFound();
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Change invoice status to Cancelled
        [HttpPatch("{id}/cancel")]
        public async Task<ActionResult> CancelInvoice(int id)
        {
            try
            {
                var result = await _invoiceService.UpdateInvoiceStatus(id, 5);
                if (!result)
                {
                    return NotFound();
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Change invoice status to Issued
        [HttpPatch("{id}/issue")]
        public async Task<ActionResult> IssueInvoice(int id)
        {
            try
            {
                var result = await _invoiceService.UpdateInvoiceStatus(id, 2);
                if (!result)
                {
                    return NotFound();
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPatch("{id}/pay")]
        public async Task<ActionResult> PaidInvoice(int id)
        {
            try
            {
                var result = await _invoiceService.UpdateInvoiceStatus(id, 4);
                if (!result)
                {
                    return NotFound();
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
