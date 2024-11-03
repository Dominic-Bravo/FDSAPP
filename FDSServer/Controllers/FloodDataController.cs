using FDSServer.Data;
using FDSServer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FDSServer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FloodDataController : ControllerBase
{
	private readonly WaterDbContext _waterDbContext;

	public FloodDataController(WaterDbContext waterDbContext)
	{
		_waterDbContext = waterDbContext;
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<Flooddatum?>> GetById(int id)
	{
		return await _waterDbContext.Flooddata.Where(x => x.Id == id).SingleOrDefaultAsync();
	}

	[HttpGet]
	public ActionResult<IEnumerable<Flooddatum>> GetAll()
	{
		return _waterDbContext.Flooddata;
	}

	[HttpGet("EachData")]

	public async Task<ActionResult<IEnumerable<Flooddatum>>> GetEachData()
	{
		var top5FloodData = await _waterDbContext.Flooddata
			.OrderByDescending(f => f.Id)
			.Take(5)
			.ToListAsync();

		return Ok(top5FloodData);
	}
}
