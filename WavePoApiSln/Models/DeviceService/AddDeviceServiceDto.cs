using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.DeviceService
{
	public class AddDeviceServiceDto
	{
		[Required]
		public string service_name { get; set; }
		[Required]
		public string service_description { get; set; }


		public decimal min_rate { get; set; } = 0;
		public decimal max_rate { get; set; } = 0;
	}
}
