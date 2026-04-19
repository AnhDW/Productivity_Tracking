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
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _response;

        public CustomersController(ICustomerService customerService, IUserService userService, IMapper mapper)
        {
            _customerService = customerService;
            _userService = userService;
            _mapper = mapper;
            _response = new ResponseDto();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] CustomerParams customerParams)
        {
            var result = await _customerService.GetAll(customerParams);

            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _response.Result = result;
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _customerService.GetById(id);
            if (customer == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Customer not found.";
                return NotFound(_response);
            }
            _response.Result = customer;
            return Ok(_response);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CustomerDto customerDto)
        {
            var customer = _mapper.Map<Customer>(customerDto);
            _customerService.Add(customer);
            if(await _userService.SaveAllChange())
            {
                _response.Message = "Thêm khách hàng thành công";
                return Ok(_response);
            }
            _response.IsSuccess = false;
            _response.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] CustomerDto customerDto)
        {
            var customer = await _customerService.GetById(customerDto.Id);
            if (customer == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Customer not found.";
                return NotFound(_response);
            }
            _customerService.Update(_mapper.Map(customerDto, customer));
            if (await _userService.SaveAllChange())
            {
                _response.Message = "Cập nhật khách hàng thành công";
                return Ok(_response);
            }
            _response.IsSuccess = false;
            _response.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerService.GetById(id);
            if (customer == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Customer not found.";
                return NotFound(_response);
            }
            _customerService.Delete(customer);
            if (await _userService.SaveAllChange())
            {
                _response.Message = "Xóa khách hàng thành công";
                return Ok(_response);
            }
            _response.IsSuccess = false;
            _response.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_response);
        }
    }
}
