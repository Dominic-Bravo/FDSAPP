using FDSServer.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static FDSServer.Data.FloodDataApi;

namespace FDSServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FloodDataController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FloodDataController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/FloodData
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FloodData>>> GetFloodData()
        {
            return await _context.FloodData.ToListAsync();
        }

        [HttpGet("Top12")]
        public async Task<ActionResult<IEnumerable<FloodData>>> GetTop12FloodData()
        {
            var top12FloodData = await _context.FloodData
                .OrderByDescending(f => f.Id) 
                .Take(12)                      
                .ToListAsync();

            return Ok(top12FloodData);
        }

        [HttpGet("EachData")]
        public async Task<ActionResult<IEnumerable<FloodData>>> GetEachData()
        {
            var top5FloodData = await _context.FloodData
                .OrderByDescending(f => f.Id)
                .Take(5)
                .ToListAsync();

            if (top5FloodData.Count < 5)
            {
                return BadRequest("Not enough entries.");
            }

            var data1 = top5FloodData[0];
            var data2 = top5FloodData[1];
            var data3 = top5FloodData[2];
            var data4 = top5FloodData[3];
            var data5 = top5FloodData[4];

            var result = new
            {
                Data1 = data1,
                Data2 = data2,
                Data3 = data3,
                Data4 = data4,
                Data5 = data5
            };

            return Ok(result);
        }

        // POST: api/FloodData
        [HttpPost]
        public async Task<ActionResult<FloodData>> PostFloodData(FloodData floodData)
        {
            _context.FloodData.Add(floodData);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFloodData), new { id = floodData.Id }, floodData);
        }
    }
}
