using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebServerBL.Dtos;
using WebServerBL.Extensions;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _response;

        public CategoriesController(ICategoryService categoryService, IUserService userService, IMapper mapper)
        {
            _categoryService = categoryService;
            _userService = userService;
            _mapper = mapper;
            _response = new ResponseDto();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] CategoryParams categoryParams)
        {
            var result = await _categoryService.GetAll(categoryParams);

            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _response.Result = result;
            return Ok(_response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _categoryService.GetById(id);
            if (category == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Category not found.";
                return NotFound(_response);
            }
            _response.Result = category;
            return Ok(_response);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CategoryDto categoryDto)
        {
            var category = _mapper.Map<Entities.Category>(categoryDto);
            _categoryService.Add(category);
            if (await _userService.SaveAllChange())
            {
                _response.Message = "Thêm danh mục thành công";
                _response.Result = category;
                return Ok(_response);
            }
            _response.IsSuccess = false;
            _response.Message = "Thêm danh mục thất bại";
            return BadRequest(_response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] CategoryDto categoryDto)
        {

            var category = await _categoryService.GetById(categoryDto.Id);
            if (category == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Không tìm thấy danh mục";
                return NotFound(_response);
            }
            _categoryService.Update(_mapper.Map(categoryDto, category));
            if (await _userService.SaveAllChange())
            {
                _response.Message = "Cập nhật danh mục thành công";
                return Ok(_response);
            }
            _response.IsSuccess = false;
            _response.Message = "Cập nhật danh mục thất bại";
            return BadRequest(_response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryService.GetById(id);
            if (category == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Không tìm thấy danh mục";
                return NotFound(_response);
            }
            _categoryService.Delete(category);
            if (await _userService.SaveAllChange())
            {
                _response.Message = "Xoá danh mục thành công";
                return Ok(_response);
            }
            _response.IsSuccess = false;
            _response.Message = "Xoá danh mục thất bại";
            return BadRequest(_response);
        }
    }
}
