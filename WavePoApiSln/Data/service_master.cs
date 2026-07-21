using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class service_master
	{
		[Key]
		public long pk_service_id { get; set; }
		public string service_name { get; set; }
		public string service_description { get; set; }
		public DateTime? created_date { get; set; }
		public DateTime? updated_date { get; set; }
		public DateTime? deleted_date { get; set; }
		public int IsDeleted { get; set; } = 0;


		public decimal min_rate { get; set; } = 0;
		public decimal max_rate { get; set; } = 0;
	}
}
