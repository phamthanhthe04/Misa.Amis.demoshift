using Microsoft.AspNetCore.Mvc;
using MISA.AMIS.SX.Core.Common;

namespace MISA.AMIS.SX.Api.Controllers
{
    [ApiController]
    [Produces("application/json")]
    public abstract class BaseController : ControllerBase
    {
        protected ActionResult ApiOk<T>(T data)
        {
            return Ok(new ApiResponse<T>(true, data));
        }

        protected ActionResult ApiCreated<T>(T data)
        {
            return Created(string.Empty, new ApiResponse<T>(true, data));
        }

        protected ActionResult ApiError(string message, int statusCode = 400)
        {
            Response.StatusCode = statusCode;
            return new JsonResult(new ApiResponse<object>(false, null, message));
        }
    }
}
