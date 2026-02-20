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
    public class PaymentMethodsController : ImisController
    {
        protected readonly PaymentMethodService _paymentMethodService;

        public PaymentMethodsController(PaymentMethodService paymentMethodService, MyDbContext context) : base(context)
        {
            _paymentMethodService = paymentMethodService;
        }

        [HttpGet("lookup")]
        [Authorize(Roles = "Admin, Manager, Receptionist")]
        public async Task<ActionResult<ApiResponse<List<LookupDto>>>> GetPaymentMethodsList()
        {
            var paymentMethods = await _paymentMethodService.GetLookupAsync();

            return HandleResult(paymentMethods);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<PagedResult<PaymentMethodDto>>>> GetAllPaymentMethods([FromQuery] PagedQueryParameters parameters)
        {
            var paymentMethods = await _paymentMethodService.GetAllPagedAsync(parameters);

            return HandleResult(paymentMethods);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<PaymentMethodDto>>> GetPaymentMethodById(int id)
        {
            var paymentMethod = await _paymentMethodService.GetByIdAsync(id);

            return HandleResult(paymentMethod);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<PaymentMethodDto>>> CreatePaymentMethod([FromBody] NewPaymentMethodDto newPaymentMethodDto)
        {
            var paymentMethod = await _paymentMethodService.CreateAsync(newPaymentMethodDto);

            return HandleResult(paymentMethod);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<PaymentMethodDto>>> UpdatePaymentMethod([FromBody] PaymentMethodDto paymentMethodDto)
        {
            var paymentMethod = await _paymentMethodService.UpdateAsync(paymentMethodDto);

            return HandleResult(paymentMethod);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<object>>> DeletePaymentMethod(int id)
        {
            var result = await _paymentMethodService.DeleteAsync(id);

            return HandleResult(result);
        }
    }
}
