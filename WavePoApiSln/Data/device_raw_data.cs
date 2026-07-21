using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class device_raw_data
	{
		[Key]
		public long pk_raw_string_id { get; set; }
		public string imei_no { get; set; }
		public DateTime raw_string_datetime { get; set; }
		public string device_raw_string { get; set; }
		public int log_by { get; set; }
		public DateTime log_date { get; set; }
	}
}
