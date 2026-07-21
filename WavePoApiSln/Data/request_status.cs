using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class request_status
	{
		[Key]
		public int request_status_id { get; set; }
		public string request_status_name { get; set; }
	}
}
