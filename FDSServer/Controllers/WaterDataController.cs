using FDSServer.Data;
using FDSServer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FDSServer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WaterDataController : ControllerBase
{
	private readonly WaterDbContext _waterDbContext;

	public WaterDataController(WaterDbContext waterDbContext)
	{
		_waterDbContext = waterDbContext;
	}

	[HttpGet("{id}")]

	public async Task<ActionResult<WaterData?>> GetById(int id)
	{
		return await _waterDbContext.WaterDatas.Where(x => x.Id == id).SingleOrDefaultAsync();
	}

	[HttpGet]
	public ActionResult<IEnumerable<WaterData>> GetAll()
	{
		return _waterDbContext.WaterDatas;
	}

	[HttpPut]
	public async Task<ActionResult> UploadData(WaterData waterData)
	{
		await _waterDbContext.WaterDatas.AddAsync(waterData);
		await _waterDbContext.SaveChangesAsync();

		return CreatedAtAction(nameof(GetById), new { id = waterData.Id }, waterData);
	}
}
