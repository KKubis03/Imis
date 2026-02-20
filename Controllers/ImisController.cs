using Imis.Data.Models;
using Imis.Data.Models.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Imis.Controllers
{
    [ApiController]
    public abstract class ImisController : ControllerBase
    {
        protected readonly MyDbContext _context;

        public ImisController(MyDbContext context)
        {
            _context = context;
        }

        [NonAction]
        protected ActionResult<ApiResponse<T>> HandleResult<T>(ServiceResult<T> result)
        {
            if (!result.Success)
            {
                return BadRequest(new ApiResponse<T>
                {
                    Success = false,
                    Message = result.Message
                });
            }

            return Ok(new ApiResponse<T>
            {
                Success = true,
                Data = result.Data,
                Message = result.Message
            });
        }

        [NonAction]
        protected ActionResult<ApiResponse<object>> HandleResult(ServiceResult result)
        {
            if (!result.Success)
            {
                return BadRequest(new ApiResponse<object> { Success = false, Message = result.Message });
            }

            return Ok(new ApiResponse<object> { Success = true, Message = result.Message });
        }
    }
}
