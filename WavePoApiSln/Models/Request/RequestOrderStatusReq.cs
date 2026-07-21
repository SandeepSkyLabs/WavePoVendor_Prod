using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Request
{
	public class RequestOrderStatusReq
	{
		//public long transaction_id { get; set; }

		[Required]
		public long fk_request_id { get; set; }
		//public int old_status_id { get; set; }
		[Required]
		public int new_status_id { get; set; }
		[Required]
		public int log_by { get; set; }
		public string Remarks { get; set; }
	}
}
