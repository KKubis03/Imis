using Imis.Data.Models;
using Imis.Data.Models.Constants;
using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.Helpers;
using Imis.Data.Models.NewDtos;
using Imis.Data.Models.QueryParameters;
using Imis.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InvoicesController : ImisController
    {
        protected readonly InvoiceService _invoiceService;

        protected readonly TemplateService _docsTemplateService;

        public InvoicesController(InvoiceService invoiceService, TemplateService docsTemplateService, MyDbContext context) : base(context)
        {
            _invoiceService = invoiceService;
            _docsTemplateService = docsTemplateService;
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin, Receptionist, Manager")]
        public async Task<ActionResult<ApiResponse<InvoiceDto>>> GetInvoiceById(int id)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);

            return HandleResult(invoice);
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Receptionist, Manager")]
        public async Task<ActionResult<ApiResponse<PagedResult<InvoiceSummaryDto>>>> GetAll([FromQuery] InvoiceQueryParameters parameters)
        {
            var invoices = await _invoiceService.GetAllPagedAsync(parameters);

            return HandleResult(invoices);
        }

        [HttpGet("get-id-by-appointment")]
        [Authorize(Roles = "Admin, Receptionist, Manager")]
        public async Task<ActionResult<ApiResponse<int>>> GetInvoiceIdByAppointmentId([FromQuery] int appointmentId)
        {
            var invoiceId = await _invoiceService.GetInvoiceIdByAppointmentId(appointmentId);

            return HandleResult(invoiceId);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Receptionist, Manager")]
        public async Task<ActionResult<ApiResponse<InvoiceDto>>> CreateInvoice([FromBody] NewInvoiceDto newInvoiceDto)
        {
            var invoice = await _invoiceService.CreateAsync(newInvoiceDto);

            return HandleResult(invoice);
        }

        [HttpPatch("{id}")]
        [Authorize(Roles = "Admin, Receptionist, Manager")]
        public async Task<ActionResult<ApiResponse<InvoiceDto>>> UpdateInvoice([FromBody] EditInvoiceDto editInvoiceDto)
        {
            var updatedInvoice = await _invoiceService.UpdateAsync(editInvoiceDto);

            return HandleResult(updatedInvoice);
        }

        [HttpPatch("{id}/items")]
        [Authorize(Roles = "Admin, Receptionist, Manager")]
        public async Task<ActionResult<ApiResponse<InvoiceDto>>> UpdateItems(int id, [FromBody] List<NewInvoiceItemDto> items)
        {
            var updatedInvoice = await _invoiceService.UpdateInvoiceItemsAsync(id, items);

            return HandleResult(updatedInvoice);
        }

        [HttpPatch("{invoiceId}/buyer-info")]
        [Authorize(Roles = "Admin, Receptionist, Manager")]
        public async Task<ActionResult<ApiResponse<InvoiceDto>>> UpdateBuyerInfo(int invoiceId, [FromBody] EditInvoiceBuyerDto invoiceBuyerDto)
        {
            var updatedInvoice = await _invoiceService.UpdateInvoiceBuyerDetailsAsync(invoiceId, invoiceBuyerDto);

            return HandleResult(updatedInvoice);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteInvoice(int id)
        {
            var result = await _invoiceService.DeleteAsync(id);

            return HandleResult(result);
        }

        [HttpPatch("{id}/cancel")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<object>> CancelInvoice(int id)
        {
            var result = await _invoiceService.UpdateInvoiceStatus(id, DefaultSettingsKeys.InvoiceCancelledStatusName);

            return HandleResult(result);
        }

        [HttpPatch("{id}/issue")]
        [Authorize(Roles = "Admin, Manager, Receptionist")]
        public async Task<ActionResult<ApiResponse<object>>> IssueInvoice(int id)
        {
            var result = await _invoiceService.UpdateInvoiceStatus(id, DefaultSettingsKeys.InvoiceIssuedStatusName);

            return HandleResult(result);
        }

        [HttpPatch("{id}/pay")]
        [Authorize(Roles = "Admin, Manager, Receptionist")]
        public async Task<ActionResult<ApiResponse<object>>> PaiInvoice(int id)
        {
            var result = await _invoiceService.UpdateInvoiceStatus(id, DefaultSettingsKeys.InvoicePaidStatusName);

            return HandleResult(result);
        }

        [HttpGet("{id}/pdf")]
        [Authorize(Roles = "Admin, Manager, Receptionist")]
        public async Task<IActionResult> GetInvoicePdf(int id)
        {
            var result = await _invoiceService.GeneratePdfAsync(id);

            if (!result.Success || result.Data == null)
            {
                return BadRequest(new { message = result.Message ?? "Failed to generate Invoice PDF" });
            }

            return File(result.Data, "application/pdf", $"Invoice_{id}.pdf");
        }
    }
}
