using Imis.Data.Models;
using Imis.Data.Models.Dtos;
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
    public class InvoiceStatusesController : ImisController
    {
        protected readonly InvoiceStatusService _invoiceStatusService;

        public InvoiceStatusesController(InvoiceStatusService invoiceStatusService, MyDbContext context) : base(context)
        {
            _invoiceStatusService = invoiceStatusService;
        }

        [HttpGet("lookup")]
        [Authorize(Roles = "Admin, Receptionist, Manager")]
        public async Task<ActionResult<ApiResponse<List<LookupDto>>>> GetPatientsList()
        {
            var invoiceStatuses = await _invoiceStatusService.GetLookupAsync();

            return HandleResult(invoiceStatuses);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<InvoiceStatusDto>>> GetInvoiceStatusById(int id)
        {
            var invoiceStatus = await _invoiceStatusService.GetByIdAsync(id);

            return HandleResult(invoiceStatus);
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Receptionist, Manager")]
        public async Task<ActionResult<ApiResponse<PagedResult<InvoiceStatusDto>>>> GetAllInvoiceStatuses([FromQuery] PagedQueryParameters parameters)
        {
            var invoiceStatuses = await _invoiceStatusService.GetAllPagedAsync(parameters);

            return HandleResult(invoiceStatuses);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<InvoiceStatusDto>>> CreateInvoiceStatus([FromBody] NewInvoiceStatusDto newInvoiceStatusDto)
        {
            var invoiceStatus = await _invoiceStatusService.CreateAsync(newInvoiceStatusDto);

            return HandleResult(invoiceStatus);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<InvoiceStatusDto>>> UpdateInvoiceStatus([FromBody] InvoiceStatusDto invoiceStatusDto)
        {
            var updatedInvoiceStatus = await _invoiceStatusService.UpdateAsync(invoiceStatusDto);

            return HandleResult(updatedInvoiceStatus);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteInvoiceStatus(int id)
        {
            var result = await _invoiceStatusService.DeleteAsync(id);

            return HandleResult(result);
        }
    }
}
