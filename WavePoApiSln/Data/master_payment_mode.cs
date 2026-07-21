using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class master_payment_mode
	{
		[Key]
		public long payment_mode_id { get; set; }
		public string payment_mode { get; set; }
	}
}
