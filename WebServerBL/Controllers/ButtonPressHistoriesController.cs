using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OfficeOpenXml;
using System.Globalization;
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
    public class ButtonPressHistoriesController : ControllerBase
    {
        private readonly IButtonPressHistoryService _buttonPressHistoryService;
        private readonly IButtonPressHistoryDynamicTableService _buttonPressHistoryDynamicTableService;
        private readonly IUserService _userService;
        private readonly IDetailService _detailService;
        private readonly ITrackOutputService _trackOutputService;
        private readonly ITimeColumnService _timeColumnService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public ButtonPressHistoriesController(IButtonPressHistoryService buttonPressHistoryService, IMapper mapper, IUserService userService, IButtonPressHistoryDynamicTableService buttonPressHistoryDynamicTableService, IDetailService detailService, ITrackOutputService trackOutputService, ITimeColumnService timeColumnService)
        {
            _buttonPressHistoryService = buttonPressHistoryService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _buttonPressHistoryDynamicTableService = buttonPressHistoryDynamicTableService;
            _detailService = detailService;
            _trackOutputService = trackOutputService;
            _timeColumnService = timeColumnService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ButtonPressHistoryParams buttonPressHistoryParams)
        {
            //var tableName = $"ButtonPressHistories_{buttonPressHistoryParams.Date.Month}_{buttonPressHistoryParams.Date.Year}";
            //_buttonPressHistoryService.MapTableName(tableName);
            var result = await _buttonPressHistoryService.GetAll(buttonPressHistoryParams);
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _responseDto.Result = result;
            return Ok(_responseDto);
        }
        [HttpGet("{date}")]
        public async Task<IActionResult> GetAllByDate(DateTime date)
        {
            var result = await _buttonPressHistoryDynamicTableService.GetButtonPressHistories(_buttonPressHistoryService.CreateTableName(date));
            _responseDto.Result = result;
            return Ok(_responseDto);
        }
        [HttpGet("{id}/{date}")]
        public async Task<IActionResult> Get(long id, DateTime date)
        {
            var tableName = $"ButtonPressHistories_{date.Month}_{date.Year}";
            if (!await _buttonPressHistoryService.TableExistsAsync(tableName))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = $"Không thấy bảng của tháng {date.Month}, năm {date.Year}";
                return NotFound(_responseDto);
            }
            _buttonPressHistoryService.MapTableName(tableName);
            var result =  await _buttonPressHistoryService.Get(id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = result;
            return Ok(_responseDto);
        }
        
        [HttpGet("time-differences/{trackOutputId}")]
        public async Task<IActionResult> TimeDifferences(long trackOutputId)
        {
            var trackOutput = await _trackOutputService.Get(trackOutputId);
            if (trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var timeColumns = await _timeColumnService.GetAll(trackOutput.Cluster.LineId, DateOnly.FromDateTime(trackOutput.Date));
            List<double?> mins = new();
            List<double?> maxs = new();
            foreach (var timeColumn in timeColumns)
            {
                var start = trackOutput.Date.Add(timeColumn.StartTime.ToTimeSpan());
                var end = trackOutput.Date.Add(timeColumn.EndTime.ToTimeSpan());
                var timeDifferencesByTimeColumn = await _buttonPressHistoryService.GetTimeDifferences(trackOutputId, start, end);
                if(timeDifferencesByTimeColumn.Count > 0)
                {
                    mins.Add(timeDifferencesByTimeColumn.Min(x=>x.TimeDifferenceInSeconds));
                    maxs.Add(timeDifferencesByTimeColumn.Max(x=>x.TimeDifferenceInSeconds));
                }
            }

            var min = mins.Min();
            var max = maxs.Max();

            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ButtonPressHistoryDto buttonPressHistoryDto)
        {
            var tableName = $"ButtonPressHistories_{buttonPressHistoryDto.CreateTime.Month}_{buttonPressHistoryDto.CreateTime.Year}";
            if(!await _buttonPressHistoryService.TableExistsAsync(tableName))
            {
                await _buttonPressHistoryService.CreateTableIfNotExistsAsync(tableName);
            }
            _buttonPressHistoryService.MapTableName(tableName);
            _buttonPressHistoryService.Add(_mapper.Map<ButtonPressHistory>(buttonPressHistoryDto));
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }
        
        [Authorize(Roles = "ADMIN")]
        [HttpPut("{trackOutputId}/{nameColumn}/{value}")]
        public async Task<IActionResult> EditOutput(long trackOutputId, string nameColumn, int value)
        {
            var trackOutput = await _trackOutputService.Get(trackOutputId);
            if(trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var timeColumn = await _timeColumnService.Get(nameColumn, trackOutput.Cluster.LineId, DateOnly.FromDateTime(trackOutput.Date));
            if(timeColumn == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var start = trackOutput.Date.Add(timeColumn.StartTime.ToTimeSpan());
            var end = trackOutput.Date.Add(timeColumn.EndTime.ToTimeSpan());
            var buttonPressHistories = await _buttonPressHistoryService.GetAllByTimeColumn(trackOutputId, start, end);

            foreach(var buttonPressHistory in buttonPressHistories)
            {
                _buttonPressHistoryService.Delete(buttonPressHistory);
            }
            
            if (value != 0)
            {
                _buttonPressHistoryService.Add(new ButtonPressHistory
                {
                    TrackOutputId = trackOutputId,
                    Quantity = value,
                    Output = 0,
                    CreateTime = trackOutput.Date.Add(timeColumn.StartTime.ToTimeSpan()).AddMinutes(1)
                });
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        } 

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ButtonPressHistoryDto buttonPressHistoryDto)
        {
            var tableName = $"ButtonPressHistories_{buttonPressHistoryDto.CreateTime.Month}_{buttonPressHistoryDto.CreateTime.Year}";
            if (!await _buttonPressHistoryService.TableExistsAsync(tableName))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = $"Không thấy bảng của tháng {buttonPressHistoryDto.CreateTime.Month}, năm {buttonPressHistoryDto.CreateTime.Year}";
                return NotFound(_responseDto);
            }
            _buttonPressHistoryService.MapTableName(tableName);
            var buttonPressHistory = await _buttonPressHistoryService.Get(buttonPressHistoryDto.Id);
            if (buttonPressHistory == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _mapper.Map(buttonPressHistoryDto, buttonPressHistory);
            _buttonPressHistoryService.Update(buttonPressHistory);
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);

        }

        [HttpDelete("{id}/{date}")]
        public async Task<IActionResult> Delete(long id, DateTime date)
        {
            var tableName = $"ButtonPressHistories_{date.Month}_{date.Year}";
            if (!await _buttonPressHistoryService.TableExistsAsync(tableName))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = $"Không thấy bảng của tháng {date.Month}, năm {date.Year}";
                return NotFound(_responseDto);
            }
            _buttonPressHistoryService.MapTableName(tableName);
            var buttonPressHistory = await _buttonPressHistoryService.Get(id);
            if (buttonPressHistory == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _buttonPressHistoryService.Delete(buttonPressHistory);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var buttonPressHistory = await _buttonPressHistoryService.Get(id);
            if (buttonPressHistory == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _buttonPressHistoryService.Delete(buttonPressHistory);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not selected");

            List<object> dataList = new List<object>();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            List<TrackOutputDto> outputList = new List<TrackOutputDto>();
            string sheetName = "";
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var package = new ExcelPackage(stream))
                {
                    for(int i = 0; i < 2; i++)
                    {

                        sheetName = package.Workbook.Worksheets[i].Name;
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[i];
                        int rowCount = worksheet.Dimension.Rows;
                        int colCount = worksheet.Dimension.Columns;

                        DateTime date = DateTime.ParseExact(sheetName, "yyyy_MM_dd", CultureInfo.InvariantCulture);

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var rowData = new Dictionary<string, string>();
                            var lineId = worksheet.Cells[row, 1].Text;
                            var detail = await _detailService.Get(worksheet.Cells[row, 3].Text);
                            if (detail == null)
                            {
                                continue;
                            }
                            var trackOutput = await _trackOutputService.GetByLine(int.Parse(lineId), detail.Id, date.Date);
                            if (trackOutput == null)
                            {
                                continue;
                            }
                            var start = int.Parse(worksheet.Cells[row, 4].Text == "" ? "0" : worksheet.Cells[row, 4].Text);
                            var end = int.Parse(worksheet.Cells[row, 5].Text == "" ? "0" : worksheet.Cells[row, 5].Text);
                            var normOutput = int.Parse(worksheet.Cells[row, 6].Text == "" ? "0" : worksheet.Cells[row, 6].Text);
                            var sOutput = int.Parse(worksheet.Cells[row, 17].Text == "" ? "0" : worksheet.Cells[row, 17].Text);
                            var startOutput = int.Parse(worksheet.Cells[row, 18].Text == "" ? "0" : worksheet.Cells[row, 18].Text);
                            trackOutput.StartNumber = start;
                            trackOutput.EndNumber = end;
                            trackOutput.NormOutput = normOutput;
                            trackOutput.StartOutput = startOutput;
                            trackOutput.Output = sOutput;

                            _trackOutputService.Update(trackOutput);

                            int output = 0;
                            for (int col = 7; col <= 16; col++)
                            {
                                string cellValue = worksheet.Cells[row, col].Text;
                                string columnName = worksheet.Cells[1, col].Text; // Tên cột từ hàng đầu tiên
                                rowData[columnName] = cellValue;
                                if (cellValue == "")
                                {
                                    continue;
                                }

                                int value = int.Parse(cellValue);
                                var timeColumn = await _timeColumnService.Get(columnName, int.Parse(lineId), DateOnly.FromDateTime(date));
                                if (CheckNumber(value)) {
                                    _buttonPressHistoryService.Add(new ButtonPressHistory
                                    {
                                        TrackOutputId = trackOutput.Id,
                                        Quantity = value / 2,
                                        Output = output+=value,
                                        CreateTime = date.Date.Add(timeColumn.EndTime.AddMinutes(-5).ToTimeSpan())
                                    });

                                    _buttonPressHistoryService.Add(new ButtonPressHistory
                                    {
                                        TrackOutputId = trackOutput.Id,
                                        Quantity = value / 2,
                                        Output = output+=value,
                                        CreateTime = date.Date.Add(timeColumn.EndTime.AddMinutes(-65).ToTimeSpan())
                                    });
                                }
                                else
                                {
                                    _buttonPressHistoryService.Add(new ButtonPressHistory
                                    {
                                        TrackOutputId = trackOutput.Id,
                                        Quantity = value / 2 + 1,
                                        Output = output += value,
                                        CreateTime = date.Date.Add(timeColumn.EndTime.AddMinutes(-5).ToTimeSpan())
                                    });

                                    _buttonPressHistoryService.Add(new ButtonPressHistory
                                    {
                                        TrackOutputId = trackOutput.Id,
                                        Quantity = value / 2,
                                        Output = output += value,
                                        CreateTime = date.Date.Add(timeColumn.EndTime.AddMinutes(-65).ToTimeSpan())
                                    });
                                }
                            }

                            outputList.Add(_mapper.Map<TrackOutputDto>(trackOutput));
                            dataList.Add(rowData);
                        }
                    }
                }

            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = outputList;
                _responseDto.Message = "Thanh cong";
                return Ok(_responseDto);
            }

            return Ok(new{dataList, sheetName });
        }

        private bool CheckNumber(int number)
        {
            if (number % 2 == 0)
                return true;
            return false;
        }
    }
}
