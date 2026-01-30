using Imis.Data.Models.EditDtos;
using Imis.Data.Models.NewDtos;
using Imis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PriceListController : Controller
    {
        protected readonly PriceListService _priceListService;
        public PriceListController(PriceListService priceListService)
        {
            _priceListService = priceListService;
        }
        [HttpPost]
        public async Task<ActionResult> CreatePriceList([FromBody] NewPriceListDto newPriceListDto)
        {
            try
            {
                var createdPriceList = await _priceListService.CreateAsync(newPriceListDto);
                return Ok(createdPriceList);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdatePriceList([FromBody] EditPriceListDto editPriceListDto)
        {
            try
            {
                var updatedPriceList = await _priceListService.UpdateAsync(editPriceListDto);
                return Ok(updatedPriceList);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePriceList(int id)
        {
            try
            {
                var result = await _priceListService.DeleteAsync(id);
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
        [HttpGet("{id}")]
        public async Task<ActionResult> GetPriceListById(int id)
        {
            try
            {
                var priceList = await _priceListService.GetByIdAsync(id);
                if (priceList != null)
                {
                    return Ok(priceList);
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        public async Task<ActionResult> GetAllPriceLists([FromQuery] string? search)
        {
            try
            {
                var priceLists = await _priceListService.GetAllAsync(search ?? string.Empty);
                return Ok(priceLists);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
