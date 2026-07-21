using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class master_support_group
	{
		[Key]
		public long support_group_id { get; set; }
		public string support_group_name { get; set; }
		public DateTime created_date { get; set; }
		public int created_by { get; set; }
		public bool IsActive { get; set; }
	}
}
