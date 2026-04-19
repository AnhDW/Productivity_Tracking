using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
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
    public class TimeColumnsController : ControllerBase
    {
        private readonly ITimeColumnService _timeColumnService;
        private readonly ITrackOutputService _trackOutputService;
        private readonly IUserService _userService;
        private readonly ILineService _lineService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public TimeColumnsController(ITimeColumnService timeColumnService, IMapper mapper, IUserService userService, ILineService lineService, ITrackOutputService trackOutputService)
        {
            _timeColumnService = timeColumnService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _lineService = lineService;
            _trackOutputService = trackOutputService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] TimeColumnParams timeColumnParams)
        {
            var result = await _timeColumnService.GetAll(timeColumnParams);
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _responseDto.Result = result;
            foreach (var item in result)
            {
                var line = await _lineService.Get(item.LineId);
                item.LineName = timeColumnParams.Language == "en" ? line.EnglishName : line.Name;
            }
            return Ok(_responseDto);
        }

        [HttpGet("name-column-by-date/{date}")]
        public async Task<IActionResult> NameColumnByDate(DateOnly date)
        {
            var result = await _timeColumnService.GetAll(date);
            var nameColumn = result.Select(x=>x.NameColumn).Distinct();
            _responseDto.Result = nameColumn;
            return Ok(_responseDto);
        }

        [HttpGet("name-column-by-date/{lineId}/{date}")]
        public async Task<IActionResult> NameColumnByDate(int lineId, DateOnly date)
        {
            var result = await _timeColumnService.GetAll(lineId, date);
            var nameColumn = result.Select(x => x.NameColumn).Distinct();
            _responseDto.Result = nameColumn;
            return Ok(_responseDto);
        }

        [HttpGet("total-seconds/{trackOutputId}")]
        public async Task<IActionResult> TotalSeconds (long trackOutputId)
        {
            var trackOutput = await _trackOutputService.Get(trackOutputId);
            if (trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var lineId = trackOutput.Cluster.LineId;
            var date = trackOutput.Date;
            var totalSeconds = await _timeColumnService.TotalSeconds(lineId, date);
            _responseDto.Result = totalSeconds;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var result = await _timeColumnService.Get(id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] TimeColumnDto timeColumnDto)
        {
            var line = await _lineService.Get(timeColumnDto.LineId);
            if(line == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Chuyền không tồn tại";
                return NotFound(_responseDto);
            }
            var isValidStartTime = await _timeColumnService.IsDateInRange(timeColumnDto.NameColumn, timeColumnDto.LineId, timeColumnDto.StartDate);
            var isValidEndTime = await _timeColumnService.IsDateInRange(timeColumnDto.NameColumn, timeColumnDto.LineId, timeColumnDto.EndDate);
            if (isValidStartTime || isValidEndTime)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = isValidStartTime ? "Thời gian bắt đầu không hợp lệ" : "Thời gian kết thúc không hợp lệ";
                return BadRequest(_responseDto);
            }
            _timeColumnService.Add(_mapper.Map<TimeColumn>(timeColumnDto));
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }
        
        [HttpPost("copy-and-paste-time-columns/{week}/{year}/{sourceLineId}/{startDate}/{endDate}/{targetLineId}")]
        public async Task<IActionResult> CopyAndPasteTimeColumns(int week, int year, int sourceLineId, DateOnly startDate, DateOnly endDate, int targetLineId)
        {
            var sourceTimeColumns = await _timeColumnService.GetAll(sourceLineId, week, year);

            foreach (var sourceTimeColumn in sourceTimeColumns)
            {
                _timeColumnService.Add(new TimeColumn
                {
                    LineId = targetLineId,
                    NameColumn = sourceTimeColumn.NameColumn,
                    StartTime = sourceTimeColumn.StartTime,
                    EndTime = sourceTimeColumn.EndTime,
                    StartDate = startDate,
                    EndDate = endDate,
                    TimeOff = sourceTimeColumn.TimeOff,
                    Mo = sourceTimeColumn.Mo,
                    Tu = sourceTimeColumn.Tu,
                    We = sourceTimeColumn.We,
                    Th = sourceTimeColumn.Th,
                    Fr = sourceTimeColumn.Fr,
                    Sa = sourceTimeColumn.Sa,
                    Su = sourceTimeColumn.Su,
                    NumberOfSeconds = sourceTimeColumn.NumberOfSeconds,
                });
                if (sourceLineId == targetLineId)
                {
                    sourceTimeColumn.EndDate = startDate.AddDays(-1);
                    _timeColumnService.Update(sourceTimeColumn);
                }
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPut("separate-the-time-frame-by-line/{lineId}/{week}/{year}/{date}")]
        public async Task<IActionResult> SeparateTheTimeFrameByLine(int lineId, int week, int year, DateOnly date)
        {
            var sourceTimeColumns = await _timeColumnService.GetAll(lineId, week, year);

            foreach (var sourceTimeColumn in sourceTimeColumns)
            {
                _timeColumnService.Add(new TimeColumn
                {
                    LineId = lineId,
                    NameColumn = sourceTimeColumn.NameColumn,
                    StartTime = sourceTimeColumn.StartTime,
                    EndTime = sourceTimeColumn.EndTime,
                    StartDate = date,
                    EndDate = sourceTimeColumn.EndDate > date ? sourceTimeColumn.EndDate : sourceTimeColumn.EndDate.AddDays(6),
                    TimeOff = sourceTimeColumn.TimeOff,
                    Mo = sourceTimeColumn.Mo,
                    Tu = sourceTimeColumn.Tu,
                    We = sourceTimeColumn.We,
                    Th = sourceTimeColumn.Th,
                    Fr = sourceTimeColumn.Fr,
                    Sa = sourceTimeColumn.Sa,
                    Su = sourceTimeColumn.Su,
                    NumberOfSeconds = sourceTimeColumn.NumberOfSeconds,
                });
                sourceTimeColumn.EndDate = date.AddDays(-1);
                _timeColumnService.Update(sourceTimeColumn);
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPut("separate-the-time-frame/{id}/{date}")]
        public async Task<IActionResult> SeparateTheTimeFrame(long id, DateOnly date)
        {
            var timeColumn = await _timeColumnService.Get(id);
            if (timeColumn == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Chuyền không tồn tại";
                return NotFound(_responseDto);
            }
            timeColumn.EndDate = date.AddDays(-1);
            _timeColumnService.Update(timeColumn);
            _timeColumnService.Add(new TimeColumn
            {
                StartDate = date,
                EndDate = timeColumn.EndDate > date ? timeColumn.EndDate : date.AddDays(365),
                NameColumn = timeColumn.NameColumn,
                StartTime = timeColumn.StartTime,
                EndTime = timeColumn.EndTime,
                TimeOff = timeColumn.TimeOff,
                LineId = timeColumn.LineId,
                Mo = timeColumn.Mo,
                Tu = timeColumn.Tu,
                We = timeColumn.We,
                Th = timeColumn.Th,
                Fr = timeColumn.Fr,
                Sa = timeColumn.Sa,
                Su = timeColumn.Su
            });
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPut("separate-the-time-frame-by-name-column/{nameColumn}/{date}")]
        public async Task<IActionResult> SeparateTheTimeFrameByNameColumn(string nameColumn, DateOnly date)
        {
            var timeColumns = await _timeColumnService.GetAll(nameColumn, date);
            if (timeColumns.Count == 0)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = $"Không tìm thấy cột thời gian chứa ngày {date}";
                return NotFound(_responseDto);
            }
            foreach (var timeColumn in timeColumns)
            {
                timeColumn.EndDate = date.AddDays(-1);
                _timeColumnService.Update(timeColumn);
                _timeColumnService.Add(new TimeColumn
                {
                    StartDate = date,
                    EndDate = timeColumn.EndDate > date ? timeColumn.EndDate : date.AddDays(365),
                    NameColumn = timeColumn.NameColumn,
                    StartTime = timeColumn.StartTime,
                    EndTime = timeColumn.EndTime,
                    TimeOff = timeColumn.TimeOff,
                    LineId = timeColumn.LineId,
                    Mo = timeColumn.Mo,
                    Tu = timeColumn.Tu,
                    We = timeColumn.We,
                    Th = timeColumn.Th,
                    Fr = timeColumn.Fr,
                    Sa = timeColumn.Sa,
                    Su = timeColumn.Su
                });
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] TimeColumnDto timeColumnDto)
        {
            var timeColumn = await _timeColumnService.Get(timeColumnDto.Id);
            if (timeColumn == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var line = await _lineService.Get(timeColumnDto.LineId);
            if (line == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Chuyền không tồn tại";
                return NotFound(_responseDto);
            }
            bool isNameExists = await _timeColumnService.CheckNameClolumn(timeColumnDto.LineId, timeColumnDto.NameColumn) && 
                timeColumnDto.LineId != timeColumn.LineId && timeColumn.NameColumn != timeColumn.NameColumn;
            if (isNameExists)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = $"Cột {timeColumnDto.NameColumn} đã tồn tại trong {line.Name}";
                return BadRequest(_responseDto);
            }
            
            bool isStartDateInRange = await _timeColumnService.IsDateInRange(timeColumnDto.NameColumn, timeColumnDto.LineId, timeColumnDto.StartDate) && timeColumnDto.StartDate != timeColumn.StartDate;
            bool isEndDateInRange = await _timeColumnService.IsDateInRange(timeColumnDto.NameColumn, timeColumnDto.LineId, timeColumnDto.EndDate) && timeColumnDto.EndDate != timeColumn.EndDate;
            
            if (isStartDateInRange && isEndDateInRange)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Thời gian bị lồng vào nhau";
                return BadRequest(_responseDto);
            }

            _mapper.Map(timeColumnDto, timeColumn);
            _timeColumnService.Update(_mapper.Map<TimeColumn>(timeColumnDto));
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var timeColumn = await _timeColumnService.Get(id);
            if (timeColumn == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _timeColumnService.Delete(timeColumn);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpDelete("delete-by-line/{lineCode}")]
        public async Task<IActionResult> DeleteByLineCode(int lineCode)
        {
            var line = await _lineService.GetByLineCode(lineCode);
            var timeColumns = await _timeColumnService.GetAll(line.Id);
            if (timeColumns.Count == 0)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            foreach (var timeColumn in timeColumns)
            {
                _timeColumnService.Delete(timeColumn);
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }
    }
}
