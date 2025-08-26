using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalesApiDemo.Data;
using SalesApiDemo.Services;

namespace SalesApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly SalesDbContext _db;
        private readonly IDataLoader _loader;
        
        public SalesController(SalesDbContext db, IDataLoader loader)
        {
            _db = db;
            _loader = loader;
        }

        [HttpPost("Load")]
        public IActionResult LoadData()
        {
            _loader.LoadSalesFromExcel("sales.xlsx");
            return Ok("Sales added succesfully!");

        }

        [HttpGet]
        public IActionResult GetSales()
        {
            return Ok(_db.Sales.ToList());

        }

        [HttpGet("summary")]
        public IActionResult GetSalesSummary()
        {
          var summary = _db.Sales
            .GroupBy(s => s.Region)
            .Select(g => new
            {
                Region = g.Key,
                TotalSales = g.Sum( x => x.Amount),
                Count = g.Count()
            })
            .ToList();


        return Ok(summary);
        }
    } 
}
