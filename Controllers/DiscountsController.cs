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
    public class DiscountsController : ImisController
    {
        protected readonly DiscountService _discountService;

        public DiscountsController(DiscountService discountService, MyDbContext context) : base(context)
        {
            _discountService = discountService;
        }

        [HttpGet("select-list")]
        [Authorize(Roles = "Admin, Manager, Receptionist")]
        public async Task<ActionResult<ApiResponse<List<LookupDto>>>> GetDiscountsList()
        {
            var discounts = await _discountService.GetLookupAsync();

            return HandleResult(discounts);
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<PagedResult<DiscountDto>>>> GetAllDiscounts([FromQuery] PagedQueryParameters parameters)
        {
            var discounts = await _discountService.GetAllPagedAsync(parameters);

            return HandleResult(discounts);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<DiscountDto>>> GetDiscountById(int id)
        {
            var discount = await _discountService.GetByIdAsync(id);

            return HandleResult(discount);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<DiscountDto>>> CreateDiscount([FromBody] NewDiscountDto discountDto)
        {
            var discount = await _discountService.CreateAsync(discountDto);

            return HandleResult(discount);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteDiscount(int id)
        {
            var result = await _discountService.DeleteAsync(id);

            return HandleResult(result);
        }
    }
}
