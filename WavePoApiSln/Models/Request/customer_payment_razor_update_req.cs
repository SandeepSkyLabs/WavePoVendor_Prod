using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Request
{
	public class customer_payment_razor_update_req
	{
		//[Required]
		//public string token_id { get; set; }
		//[Required]
		//public string refrence_no { get; set; }

		[Required]
		public string? payment_id { get; set; }

		//public string? request_responce { get; set; }
	}
}
