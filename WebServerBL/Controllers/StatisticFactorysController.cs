using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class StatisticFactorysController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IFactoryService _factoryService;
        private readonly IEnterpriseService _enterpriseService;
        private readonly ITrackOutputService _trackOutputService;
        private readonly IButtonPressHistoryService _buttonPressHistoryService;
        private readonly ICategoryService _categoryService;
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly ILineService _lineService;
        private readonly IMapper _mapper;
        protected ResponseDto _response;
        public StatisticFactorysController(IUserService userService, IFactoryService factoryService, IEnterpriseService enterpriseService, IMapper mapper, ILineService lineService, ITrackOutputService trackOutputService, IButtonPressHistoryService buttonPressHistoryService, ICategoryService categoryService, IProductService productService, IOrderService orderService, ICustomerService customerService)
        {
            _userService = userService;
            _factoryService = factoryService;
            _enterpriseService = enterpriseService;
            _lineService = lineService;
            _mapper = mapper;
            _response = new ResponseDto();
            _trackOutputService = trackOutputService;
            _buttonPressHistoryService = buttonPressHistoryService;
            _categoryService = categoryService;
            _productService = productService;
            _orderService = orderService;
            _customerService = customerService;
        }

        [HttpGet("statistic-factories-table/{date}")]
        public async Task<IActionResult> StatisticFactoriesTable(DateTime date)
        {
            var factories = await _factoryService.GetAll();
            var enterprises = await _enterpriseService.GetAll();
            var outputsByEnterprises = new List<(int enterpriseId, int output)>();
            foreach (var enterprise in enterprises)
            {
                var lines = await _lineService.GetLinesByEnterpriseId(enterprise.Id);
                var trackOutputs = await _trackOutputService.GetLastDetailsByLines(lines.Select(x => x.Id).ToList(), date);
                var enterpriseOutput = 0;
                foreach (var trackOutput in trackOutputs)
                {
                    var sumOutputByDate = await _buttonPressHistoryService.SumOutputByDate(trackOutput.Id);
                    enterpriseOutput += sumOutputByDate;
                }
                outputsByEnterprises.Add((enterprise.Id, enterpriseOutput));
            }
            var result = (from f in factories
                          join e in enterprises on f.Id equals e.FactoryId into fe
                          from e in fe.DefaultIfEmpty()
                          join o in outputsByEnterprises on e?.Id equals o.enterpriseId into eo
                          from o in eo.DefaultIfEmpty()
                          group new { e, o } by new { f.Id, f.Name } into g
                          select new
                          {
                              FactoryId = g.Key.Id,
                              FactoryName = g.Key.Name,
                              Enterprises = g
                              .Where(x => x.e != null)
                              .ToDictionary(
                                  x => x.e.Name, // 👈 Tên Enterprise làm key
                                  x => new
                                  {
                                      Id = x.e.Id,
                                      Name = x.e.Name,
                                      Output = x.o.output
                                  }
                              )
                          }).ToList();

            _response.Result = new {
                factoriesName = factories.Select(x=>x.Name),
                enterprisesName = enterprises.Select(x=>x.Name).Distinct(),
                output = result
            };
            return Ok(_response);
        }

        [HttpGet("output-factories-chart/{date}")]
        public async Task<IActionResult> OutputFactoryChart(DateTime date)
        {
            var factories = await _factoryService.GetAll();
            var enterprises = await _enterpriseService.GetAll();
            var outputsByEnterprises = new List<(int enterpriseId, int output)>();
            foreach (var enterprise in enterprises)
            {
                var lines = await _lineService.GetLinesByEnterpriseId(enterprise.Id);
                var trackOutputs = await _trackOutputService.GetLastDetailsByLines(lines.Select(x => x.Id).ToList(), date);
                var enterpriseOutput = 0;
                foreach (var trackOutput in trackOutputs)
                {
                    var sumOutputByDate = await _buttonPressHistoryService.SumOutputByDate(trackOutput.Id);
                    enterpriseOutput += sumOutputByDate;
                }
                outputsByEnterprises.Add((enterprise.Id, enterpriseOutput));
            }
            var result = (from f in factories
                          join e in enterprises on f.Id equals e.FactoryId into fe
                          from e in fe.DefaultIfEmpty()
                          join o in outputsByEnterprises on e?.Id equals o.enterpriseId into eo
                          from o in eo.DefaultIfEmpty()
                          group o by new { f.Id, f.Name } into g
                          select new
                          {
                              FactoryId = g.Key.Id,
                              FactoryName = g.Key.Name,
                              Output = g.Sum(x=>x.output)
                          }).AsQueryable();

            _response.Result = new { 
                factoriesName = result.Select(x=>x.FactoryName),
                output = result.Select(x => x.Output)
            };
            return Ok(_response);
        }

        [HttpGet("statistic-enterprises-table/{factoryId}/{date}")]
        public async Task<IActionResult> StatisticEnterprisesTable(int factoryId, DateTime date)
        {
            var enterprises = await _enterpriseService.GetEnterprisesByFactoryId(factoryId);
            var lines = await _lineService.GetLines();
            var outputsByLines = new List<(int lineId, int output)>();
            foreach (var enterprise in enterprises)
            {
                var linesByEnterprise = lines.Where(x => x.EnterpriseId == enterprise.Id).ToList();
                var trackOutputs = await _trackOutputService.GetLastDetailsByLines(linesByEnterprise.Select(x => x.Id).ToList(), date);
                foreach (var trackOutput in trackOutputs)
                {
                    var sumOutputByDate = await _buttonPressHistoryService.SumOutputByDate(trackOutput.Id);
                    outputsByLines.Add((trackOutput.Cluster.LineId, sumOutputByDate));
                }
            }
            var result = (from e in enterprises
                          join l in lines on e.Id equals l.EnterpriseId into el
                          from l in el.DefaultIfEmpty()
                          join o in outputsByLines on l?.Id equals o.lineId into lo
                          from o in lo.DefaultIfEmpty()
                          group new { l, o } by new { e.Id, e.Name } into g

                          select new
                          {
                              EnterpriseId = g.Key.Id,
                              EnterpriseName = g.Key.Name,
                              Line = g.Where(x => x.l != null)
                                  .ToDictionary(x => x.l.Name,
                                  x => new
                                  {
                                      LineId = x.l.Id,
                                      LineName = x.l.Name,
                                      Output = x.o.output
                                  })
                          }).ToList();

            _response.Result = new
            {
                enterprisesName = enterprises.Select(x => x.Name),
                linesName = lines.Select(x => x.Name),
                output = result
            };
            return Ok(_response);
        }

        [HttpGet("output-enterprises-chart/{factoryId}/{date}")]
        public async Task<IActionResult> OutputEnterprisesChart(int factoryId, DateTime date)
        {
            var enterprises = await _enterpriseService.GetEnterprisesByFactoryId(factoryId);
            var lines = await _lineService.GetLines();
            var outputsByLines = new List<(int lineId, int output)>();
            foreach (var enterprise in enterprises)
            {
                var linesByEnterprise = lines.Where(x => x.EnterpriseId == enterprise.Id).ToList();
                var trackOutputs = await _trackOutputService.GetLastDetailsByLines(linesByEnterprise.Select(x => x.Id).ToList(), date);
                foreach (var trackOutput in trackOutputs)
                {
                    var sumOutputByDate = await _buttonPressHistoryService.SumOutputByDate(trackOutput.Id);
                    outputsByLines.Add((trackOutput.Cluster.LineId, sumOutputByDate));
                }
            }
            var result = (from e in enterprises
                          join l in lines on e.Id equals l.EnterpriseId into el
                          from l in el.DefaultIfEmpty()
                          join o in outputsByLines on l?.Id equals o.lineId into lo
                          from o in lo.DefaultIfEmpty()
                          group o by new {e.Id, e.Name } into g
                          select new
                          {
                              EnterpriseId = g.Key.Id,
                              EnterpriseName = g.Key.Name,
                              Output = g.Sum(x=>x.output),
                          }).AsQueryable();

            _response.Result = new
            {
                enterprisesName = result.Select(x=>x.EnterpriseName),
                output = result.Select(x=>x.Output)
            };
            return Ok(_response);
        }

        [HttpGet("quantity-by-category-chart")]
        public async Task<IActionResult> QuantityByCategoryChart()
        {
            var categories = await _categoryService.GetAll();
            var products = await _productService.GetAll();
            var orders = await _orderService.GetAll();

            var result = (from c in categories
                          join p in products on c.Id equals p.CategoryId into cp
                          from p in cp.DefaultIfEmpty()
                          join o in orders on p.Id equals o.ProductId into po
                          from o in po.DefaultIfEmpty()
                          group o by new { c.Id, c.Name } into g
                          select new
                          {
                              CategoryId = g.Key.Id,
                              CategoryName = g.Key.Name,
                              Quantity = g.Sum(x => x == null ? 0 : x.Quantity)
                          }).AsQueryable();

            _response.Result = new
            {
                CategoryName = result.Select(x => x.CategoryName),
                Quantity = result.Select(x => x.Quantity)
            };
            return Ok(_response);
        }

        [HttpGet("quantity-by-customer-chart")]
        public async Task<IActionResult> QuantityByCustomerChart()
        {
            var customers = await _customerService.GetAll();
            var orders = await _orderService.GetAll();

            var result = (from c in customers
                          join o in orders on c.Id equals o.CustomerId into co
                          from o in co.DefaultIfEmpty()
                          group o by new { c.Id, c.Name } into g
                          select new
                          {
                              CustomerId = g.Key.Id,
                              CustomerName = g.Key.Name,
                              Quantity = g.Sum(x => x == null ? 0 : x.Quantity)
                          }).AsQueryable();
            _response.Result = new
            {
                CustomerName = result.Select(x => x.CustomerName),
                Quantity = result.Select(x => x.Quantity)
            };
            return Ok(_response);
        }

        [HttpGet("output-by-enterprises-chart/{date}")]
        public async Task<IActionResult> OutputByEnterprisesChart(DateTime date)
        {
            var factories = await _factoryService.GetAll();
            var enterprises = await _enterpriseService.GetAll();
            var lines = await _lineService.GetLines();
            var outputsByEnterprises = new List<(int enterpriseId, string enterpriseName, int output)>();
            var enterpriseNames = enterprises.Select(x => x.Name).Distinct().ToList();
            foreach (var enterprise in enterprises)
            {
                var linesByEnterprise = lines.Where(x => x.EnterpriseId == enterprise.Id).ToList();
                var trackOutputs = await _trackOutputService.GetLastDetailsByLines(linesByEnterprise.Select(x => x.Id).ToList(), date);
                var enterpriseOutput = 0;
                foreach (var trackOutput in trackOutputs)
                {
                    var sumOutputByDate = await _buttonPressHistoryService.SumOutputByDate(trackOutput.Id);
                    var line = lines.FirstOrDefault(x => x.Id == trackOutput.Cluster.LineId);
                    enterpriseOutput += sumOutputByDate;
                }
                outputsByEnterprises.Add((enterprise.Id, enterprise.Name, enterpriseOutput));
            }
            //var result = (from f in factories
            //              join e in enterprises on f.Id equals e.FactoryId into fe
            //              from e in fe.DefaultIfEmpty()
            //              join o in outputsByEnterprises on e?.Id equals o.enterpriseId into eo
            //              from o in eo.DefaultIfEmpty()
            //              group o by new { f.Id, f.Name } into g
            //              select new
            //              {
            //                  FactoryId = g.Key.Id,
            //                  FactoryName = g.Key.Name,
            //                  OutputsByEnterprises = g.Select(x => new
            //                  {
            //                      EnterpriseId = x.enterpriseId,
            //                      EnterpriseName = x.enterpriseName,
            //                      Output = x.output
            //                  }),
            //              }).AsQueryable();
            var result = factories.Select(f => new
            {
                FactoryId = f.Id,
                FactoryName = f.Name,
                OutputsByEnterprises = enterpriseNames.Select(name =>
                {
                    var enterprise = enterprises.FirstOrDefault(e => e.Name == name && e.FactoryId == f.Id);
                    var data = enterprise == null ? new() : outputsByEnterprises.FirstOrDefault(o => o.enterpriseId == enterprise.Id);
                    return new
                    {
                        EnterpriseId = enterprise?.Id,
                        EnterpriseName = name,
                        BorderColor = enterprise == null ? "black" : enterprise.BorderColor,
                        BackgroundColor = enterprise == null ? "black" : enterprise.BackgroundColor,
                        Output = enterprise != null ? data.output : (int?)null
                    };
                }).ToList()
            });
            _response.Result = new { enterpriseNames, Factories = result };
            return Ok(_response);
        }

        [HttpGet("output-by-lines-chart/{factoryId}/{date}")]
        public async Task<IActionResult> OutputByLinesChart(int factoryId, DateTime date)
        {
            var enterprises = await _enterpriseService.GetEnterprisesByFactoryId(factoryId);
            var lines = await _lineService.GetLines();
            var lineNames = lines.Select(x => x.Name).Distinct().ToList();
            var outputsByLines = new List<(int lineId, string lineName, int output)>();
            foreach (var enterprise in enterprises)
            {
                var linesByEnterprise = lines.Where(x => x.EnterpriseId == enterprise.Id).ToList();
                var trackOutputs = await _trackOutputService.GetLastDetailsByLines(linesByEnterprise.Select(x => x.Id).ToList(), date);
                foreach (var trackOutput in trackOutputs)
                {
                    var sumOutputByDate = await _buttonPressHistoryService.SumOutputByDate(trackOutput.Id);
                    var line = lines.FirstOrDefault(x => x.Id == trackOutput.Cluster.LineId);
                    outputsByLines.Add((line.Id, line.Name, sumOutputByDate));
                }
            }

            var result = enterprises.Select(e => new
            {
                EnterpriseId = e.Id,
                EnterpriseName = e.Name,
                OutputsByLines = lineNames
                    .Select(name =>
                    {
                        var line = lines.FirstOrDefault(x => x.Name == name && x.EnterpriseId == e.Id);
                        var data = line == null ? new() : outputsByLines.FirstOrDefault(o => o.lineId == line.Id);
                        return new
                        {
                            LineId = line?.Id,
                            LineName = name,
                            BorderColor = line == null ? "black" : line.BorderColor,
                            BackgroundColor = line == null ? "black" : line.BackgroundColor,
                            Output = line != null ? data.output : (int?)null,
                        };
                    }).ToList()
            });
            _response.Result = new { lineNames, Enterprises = result };
            return Ok(_response);
        }
    }
}
