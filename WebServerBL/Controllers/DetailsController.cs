using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OfficeOpenXml;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Extensions;
using WebServerBL.Helpers;
using WebServerBL.Services;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class DetailsController : ControllerBase
    {
        private readonly IDetailService _detailService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public DetailsController(IDetailService detailService, IMapper mapper, IUserService userService)
        {
            _detailService = detailService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] DetailParams detailParams)
        {
            var result = await _detailService.GetAll(detailParams);
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("{clusterId}/{date}")]
        public async Task<IActionResult> GetDetails(int clusterId, DateTime date)
        {
            var details = await _detailService.GetAll();
            var detailsExisted = await _detailService.GetAll(clusterId, date);
            var result = details
                .Where(item1 => detailsExisted.All(item2 => item2.Id != item1.Id))
                .ToList();
            _responseDto.Result = result;
            return Ok(_responseDto);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _detailService.Get(id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpPost("check-detail-name")]
        public async Task<IActionResult> CheckDetailName([FromBody] List<string> detailNames)
        {
            var detailNotExists = new List<string>();
            foreach (var detailName in detailNames)
            {
                if (await _detailService.CheckDetailName(detailName)) continue;

                detailNotExists.Add(detailName);
            }
            _responseDto.Result = detailNotExists.Distinct();
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] DetailDto detailDto)
        {
            if (await _detailService.CheckDetailCode(detailDto.DetailCode) || await _detailService.CheckDetailName(detailDto.Name))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Tên chi tiết hoặc mã chi tiết đã tồn tại";
                return BadRequest(_responseDto);
            }
            _detailService.Add(_mapper.Map<Detail>(detailDto));
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] DetailDto detailDto)
        {
            var result = await _detailService.Get(detailDto.Id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            bool isDetailCode = await _detailService.CheckDetailCode(detailDto.DetailCode) && detailDto.DetailCode != result.DetailCode;
            bool isDetailName = await _detailService.CheckDetailName(detailDto.Name) && detailDto.Name != result.Name;
            if (isDetailCode || isDetailName)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Tên chuyền hoặc mã chuyền đã tồn tại";
                return BadRequest(_responseDto);
            }
            if(detailDto.EnglishName != null)
            {
                result.EnglishName = detailDto.EnglishName;
            }
            _mapper.Map(detailDto, result);
            _detailService.Update(result);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thay đổi thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thay đổi";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _detailService.Get(id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _detailService.Delete(result);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        [HttpPost("upload/{sheetNumber}")]
        public async Task<IActionResult> Upload(IFormFile file, int sheetNumber)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not selected");

            List<object> dataList = new List<object>();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            List<TrackOutputDto> outputList = new List<TrackOutputDto>();
            string sheetName = "";
            int ct  = 15;
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var package = new ExcelPackage(stream))
                {
                    //sheetName = package.Workbook.Worksheets[sheetNumber].Name;
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[sheetNumber];
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = worksheet.Dimension.Columns;
                    for (int row = 2; row <= rowCount; row++)
                    {
                        var rowData = new Dictionary<string, string>();
                        var lineId = worksheet.Cells[row, 1].Text;
                        var detail = await _detailService.Get(worksheet.Cells[row, 1].Text);
                        if (detail != null)
                        {
                            continue;
                        }
                        string cellValue = worksheet.Cells[row, 1].Text;
                        string columnName = worksheet.Cells[1, 1].Text;
                        _detailService.Add(new Detail
                        {
                            DetailCode = $"CT{ct+=1}",
                            Name = cellValue
                        });
                        rowData[columnName] = cellValue;    
                        dataList.Add(rowData);
                    }
                }

            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = outputList;
                _responseDto.Message = "Thanh cong";
                return Ok(_responseDto);
            }

            return Ok(new { dataList, sheetName });
        }
    }
}
