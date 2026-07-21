using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class user_device_sub_request
	{
		[Key]
		public long pk_device_request_subid { get; set; }
		public int fk_device_id { get; set; }
		public long fk_service_id { get; set; }
		public DateTime creation_date { get; set; }=DateTime.Now;
		

				public long fk_device_request_id { get; set; }
	}
}
