using Microsoft.AspNetCore.Mvc;
using SinglePageArchitecture.ApplicationServices.Dtos.OrderDtos;
using SinglePageArchitecture.ApplicationServices.Services.Contracts;
using SinglePageArchitecture.Frameworks;
using SinglePageArchitecture.Frameworks.ResponseFrameworks;
using System.Net;

namespace SinglePageArchitecture.Controllers
{
    public class OrderController : Controller
    {
        #region [- Private Fields -]
        private readonly IOrderApplicationService _orderApplicationService;
        #endregion

        #region [- Ctor -]
        public OrderController(IOrderApplicationService orderApplicationService)
        {
            _orderApplicationService = orderApplicationService;
        }
        #endregion

        #region [- Index -]
        public IActionResult Index()
        {
            return View();
        }
        #endregion

        #region [- Post -]
        [HttpPost]
        public async Task<IActionResult> PostOrderHeaderDto([FromBody] PostOrderHeaderDto dto)
        {
            try
            {
                var result = await _orderApplicationService.PostAsync(dto);

                if (!result.IsSuccessful)
                {
                    return BadRequest(new { message = result.Message });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"FULL ERROR: {ex.ToString()}");
                return StatusCode(500, new { message = "خطای غیرمنتظره در سرور", details = ex.Message });
            }
        }
        #endregion

        #region [- Put -]
        [HttpPut]
        public async Task<JsonResult> Put([FromBody] PutOrderHeaderDto dto)
        {
            try
            {
                var result = await _orderApplicationService.PutAsync(dto);
                return Json(result);
            }
            catch (Exception)
            {
                return Json(new Response<PutOrderHeaderDto>(false, HttpStatusCode.InternalServerError, ResponseMessages.Error, null));
            }
        }
        #endregion

        #region [- Delete -]
        [HttpDelete]
        public async Task<JsonResult> Delete([FromBody] DeleteOrderDto dto)
        {
            try
            {
                var result = await _orderApplicationService.DeleteAsync(dto);
                return Json(result);
            }
            catch (Exception)
            {
                return Json(new Response<DeleteOrderDto>(false, HttpStatusCode.InternalServerError, ResponseMessages.Error, null));
            }
        }
        #endregion

        #region [- GetAll -]
        [HttpGet]
        public async Task<JsonResult> GetAll()
        {
            try
            {
                var result = await _orderApplicationService.GetAllAsync();
                return Json(result);
            }
            catch (Exception)
            {
                return Json(new Response<object>(false, HttpStatusCode.InternalServerError, ResponseMessages.Error, null));
            }
        }
        #endregion

        #region [- GetById -]
        [HttpGet]
        public async Task<JsonResult> GetById(Guid id)
        {
            try
            {
                var param = new GetOrderDto { Id = id };
                var result = await _orderApplicationService.GetByIdAsync(param);
                return Json(result);
            }
            catch (Exception)
            {
                return Json(new Response<GetOrderDto>(false, HttpStatusCode.InternalServerError, ResponseMessages.Error, null));
            }
        }
        #endregion
    }
}