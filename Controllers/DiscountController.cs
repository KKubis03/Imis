using Imis.Data.Models.Dtos;
using Imis.Data.Models.EditDtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountController : Controller
    {
        protected readonly DiscountService _discountService;
        public DiscountController(DiscountService discountService)
        {
            _discountService = discountService;
        }
        [HttpGet]
        public async Task<ActionResult> GetAllDiscounts([FromQuery] string? search)
        {
            var discounts = await _discountService.GetAllAsync(search);
            return Ok(discounts);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetDiscountById(int id)
        {
            try
            {
                var discount = await _discountService.GetByIdAsync(id);
                return Ok(discount);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        public async Task<ActionResult> CreateDiscount([FromBody] NewDiscountDto discountDto)
        {
            try
            {
                var createdDiscount = await _discountService.CreateAsync(discountDto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDiscount(int id)
        {
            var result = await _discountService.DeleteAsync(id);
            if (result)
            {
                return NoContent();
            }
            return NotFound($"Discount with id {id} not found");
        }
    }
}
