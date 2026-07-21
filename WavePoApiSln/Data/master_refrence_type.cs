using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class master_refrence_type
	{
		[Key]
		public long pk_reftye_id { get; set; }
		public string ref_type_name { get; set; }
		public int created_by { get; set; }
		public DateTime created_date { get; set; }
		public int is_deleted { get; set; }
	}
}
