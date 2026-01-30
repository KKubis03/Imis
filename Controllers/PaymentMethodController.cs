using Imis.Data.Models.Dtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentMethodController : Controller
    {
        protected readonly PaymentMethodService _paymentMethodService;
        public PaymentMethodController(PaymentMethodService paymentMethodService)
        {
            _paymentMethodService = paymentMethodService;
        }
        [HttpGet]
        public async Task<ActionResult> GetAllPaymentMethods(string? search)
        {
            try
            {
                var paymentMethods = await _paymentMethodService.GetAllAsync(search);
                return Ok(paymentMethods);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetPaymentMethodById(int id)
        {
            try
            {
                var paymentMethod = await _paymentMethodService.GetByIdAsync(id);
                if (paymentMethod == null)
                {
                    return NotFound();
                }
                return Ok(paymentMethod);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        public async Task<ActionResult> CreatePaymentMethod([FromBody] NewPaymentMethodDto newPaymentMethodDto)
        {
            try
            {
                var createdPaymentMethod = await _paymentMethodService.CreateAsync(newPaymentMethodDto);
                return Ok(createdPaymentMethod);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdatePaymentMethod([FromBody] PaymentMethodDto paymentMethodDto)
        {
            try
            {
                var updatedPaymentMethod = await _paymentMethodService.UpdateAsync(paymentMethodDto);
                return Ok(updatedPaymentMethod);
            }
            catch (KeyNotFoundException knfEx)
            {
                return NotFound(knfEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePaymentMethod(int id)
        {
            try
            {
                await _paymentMethodService.DeleteAsync(id);
                return Ok();
            }
            catch (KeyNotFoundException knfEx)
            {
                return NotFound(knfEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
