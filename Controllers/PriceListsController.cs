using Imis.Data.Models;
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
    public class PriceListsController : ImisController
    {
        protected readonly PriceListService _priceListService;

        public PriceListsController(PriceListService priceListService, MyDbContext context) : base(context)
        {
            _priceListService = priceListService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<PriceListDto>>> CreatePriceList([FromBody] NewPriceListDto newPriceListDto)
        {
            var priceList = await _priceListService.CreateAsync(newPriceListDto);

            return HandleResult(priceList);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<PriceListDto>>> UpdatePriceList([FromBody] EditPriceListDto editPriceListDto)
        {
            var priceList = await _priceListService.UpdateAsync(editPriceListDto);

            return HandleResult(priceList);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<object>>> DeletePriceList(int id)
        {
            var result = await _priceListService.DeleteAsync(id);

            return HandleResult(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<PriceListDto>>> GetPriceListById(int id)
        {
            var priceList = await _priceListService.GetByIdAsync(id);

            return HandleResult(priceList);
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<ActionResult<ApiResponse<PagedResult<PriceListDto>>>> GetAllPriceLists([FromQuery] PagedQueryParameters parameters)
        {
            var priceLists = await _priceListService.GetAllPagedAsync(parameters);

            return HandleResult(priceLists);
        }

        [HttpGet("prices")]
        public async Task<ActionResult<ApiResponse<List<PriceListItemDto>>>> GetPrices()
        {
            var priceList = await _priceListService.GetAllPricesAsync();

            return HandleResult(priceList);
        }
    }
}
