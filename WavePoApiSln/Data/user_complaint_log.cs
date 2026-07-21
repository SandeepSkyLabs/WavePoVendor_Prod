using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class user_complaint_log
	{
		[Key]
		public long pk_complaint_log_id { get; set; }
		public long fk_complaint_id { get; set; }
		public string action_description { get; set; }
		public long fk_complaint_status_id { get; set; }
		public int log_for { get; set; }
		public int log_by { get; set; }
		public DateTime log_datetime { get; set; }
	}
}
