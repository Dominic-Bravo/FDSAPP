using FDSServer.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FDSServer.Data
{
	public class WaterDbContext : IdentityDbContext
	{
		public WaterDbContext(DbContextOptions<WaterDbContext> options) : base(options) { }

		public virtual DbSet<Flooddatum> Flooddata { get; set; }

		public virtual DbSet<WaterData> WaterDatas { get; set; }
	}
}
