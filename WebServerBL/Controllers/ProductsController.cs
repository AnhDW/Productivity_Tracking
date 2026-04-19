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
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        protected ResponseDto _responseDto;
        public ProductsController(IProductService productService, IMapper mapper, IUserService userService)
        {
            _productService = productService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProductParams productParams)
        {
            var result = await _productService.GetAll(productParams);

            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));

            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _productService.Get(id);
            if(result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ProductDto productDto)
        {
            if(await _productService.CheckProductCode(productDto.ProductCode) || await _productService.CheckProductName(productDto.Name))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Mã sản phẩm hoặc tên sản phẩm đã tồn tại";
                return BadRequest(_responseDto);
            }
            var product = _mapper.Map<Product>(productDto);
            _productService.Add(product);
            if(await _userService.SaveAllChange())
            {
                _responseDto.Result = product;
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ProductDto productDto)
        {
            var result = await _productService.Get(productDto.Id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            bool isProductCodeExists = await _productService.CheckProductCode(productDto.ProductCode) && productDto.ProductCode != result.ProductCode;
            bool isProductNameExists = await _productService.CheckProductName(productDto.Name) && productDto.Name != result.Name;
            if (isProductCodeExists || isProductNameExists)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Mã sản phẩm hoặc tên sản phẩm đã tồn tại";
                return BadRequest(_responseDto);
            }
            _mapper.Map(productDto, result);
            _productService.Update(result);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productService.Get(id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _productService.Delete(result);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }
    }
}
