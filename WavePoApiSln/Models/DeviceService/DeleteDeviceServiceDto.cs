using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.DeviceService
{
	public class DeleteDeviceServiceDto
	{
		[Required]
		public long pk_service_id { get; set; }
	}
}
