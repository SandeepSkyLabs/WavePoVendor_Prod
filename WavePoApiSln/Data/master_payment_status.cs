using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class master_payment_status
	{
		[Key]
		public long payment_status_id { get; set; }
		public string patment_status { get; set; }
	}
}
