using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class user_otp
	{
		[Key]
		public Guid otp_id { get; set; }
		public string otp_type { get; set; }
		public string otp_on { get; set; }
		public string otp { get; set; }
		public DateTime created_on { get; set; }
		public DateTime updated_on { get; set; }

		
		public int opt_status { get; set; }
		public int emp_id { get; set; }
	}
}
