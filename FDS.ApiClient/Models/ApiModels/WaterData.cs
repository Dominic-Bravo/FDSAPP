using System;
using System.Collections.Generic;
using System.Text;

namespace FDS.ApiClient.Models.ApiModels
{
	public class WaterData
	{
		public int Id { get; set; }

		public DateTime? Timestamp { get; set; }

		public decimal WaterFlow { get; set; }

		public decimal WaterLevel { get; set; }
	}
}
