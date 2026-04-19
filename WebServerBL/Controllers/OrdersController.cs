using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Extensions;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IProductionPlanService _productionPlanService;
        private readonly IProductService _productService;
        private readonly ITrackOutputService _trackOutputService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;
        public OrdersController(IOrderService orderService, IProductionPlanService productionPlanService, IProductService productService, IMapper mapper, IUserService userService, ITrackOutputService trackOutputService)
        {
            _orderService = orderService;
            _productionPlanService = productionPlanService;
            _productService = productService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _trackOutputService = trackOutputService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] OrderParams orderParams)
        {
            var result = await _orderService.GetAll(orderParams);

            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("order-by-track-output/{trackOutputId}")]
        public async Task<IActionResult> GetAll(long trackOutputId)
        {
            var trackOutput = await _trackOutputService.Get(trackOutputId);
            if (trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var result = await _orderService.GetAll(DateOnly.FromDateTime(trackOutput.Date));

            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _orderService.Get(id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = _mapper.Map<OrderDto>(result);
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] OrderDto orderDto)
        {
            var product = await _productService.Get(orderDto.ProductId);
            if (product == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _orderService.Add(_mapper.Map<Order>(orderDto));
            if(await _userService.SaveAllChange())
            {
                _responseDto.IsSuccess = true;
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] OrderDto orderDto)
        {
            var order = await _orderService.Get(orderDto.Id);
            var product = await _productService.Get(orderDto.ProductId);

            if (order == null || product == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var orderBefore = await _orderService.GetOrderBefore(orderDto.Id);
            if(orderDto.StartNumber == null)
            {
                orderDto.StartNumber = orderBefore == null ? 1 : orderBefore.Quantity + 1;
                orderDto.EndNumber = orderBefore == null ? orderDto.Quantity : orderBefore.Quantity + orderDto.Quantity;
            } else
            {
                orderDto.EndNumber = orderDto.StartNumber + orderDto.Quantity;
            }

            _mapper.Map(orderDto, order);
            _orderService.Update(_mapper.Map<Order>(orderDto));

            if (await _userService.SaveAllChange())
            {
                _responseDto.IsSuccess = true;
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _orderService.Get(id);

            if (order == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _orderService.Delete(order);

            if (await _userService.SaveAllChange())
            {
                _responseDto.IsSuccess = true;
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

    }
}
