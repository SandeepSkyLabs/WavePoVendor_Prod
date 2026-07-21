using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class user_service_transaction
	{
		[Key]
		public long transaction_id { get; set; }
		public long fk_service_id { get; set; }
		public int old_status_id { get; set; }
		public int new_status_id { get; set; }
		public DateTime log_date { get; set; } = DateTime.Now;
		public int log_by { get; set; }
		public int service_type_id { get; set; }
		public string Remarks { get; set; }
	}
}
