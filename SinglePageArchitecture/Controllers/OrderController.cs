using SinglePageArchitecture.ApplicationServices.Services.Contracts;
using SinglePageArchitecture.ApplicationServices.Dtos.OrderDtos;
using Microsoft.AspNetCore.Mvc;

namespace SinglePageArchitecture.Controllers
{
    public class OrderController : Controller
    {
        #region [- Private Fields -]
        private readonly IOrderApplicationService _orderApplicationService;
        #endregion

        #region [- Ctor() -]
        public OrderController(IOrderApplicationService orderApplicationService)
        {
            _orderApplicationService = orderApplicationService;
        }
        #endregion

        #region [- Index() -]
        public IActionResult Index()
        {
            return View();
        }
        #endregion

        #region [- Post() -]
        [HttpPost]
        public async Task<IActionResult> PostOrderHeaderDto([FromBody] PostOrderHeaderDto dto)
        {

            var result = await _orderApplicationService.PostAsync(dto);

            if (!result.IsSuccessful)
            {
                return BadRequest(new { message = result.Message });
            }
            return Ok(result);
        }
        #endregion

        #region [- Delete() -]
        [HttpDelete]
        public async Task<JsonResult> Delete([FromBody] DeleteOrderDto dto)
        {
            var result = await _orderApplicationService.DeleteAsync(dto);
            return Json(result);
        }
        #endregion

        #region [- GetAll() -]
        [HttpGet]
        public async Task<JsonResult> GetAll()
        {
            var result = await _orderApplicationService.GetAllAsync();
            return Json(result);
        }
        #endregion

        #region [- GetById() -]
        [HttpGet]
        public async Task<JsonResult> GetById(Guid id)
        {
            var param = new GetOrderDto { Id = id };
            var result = await _orderApplicationService.GetByIdAsync(param);
            return Json(result);
        }
        #endregion
    }
}