using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class master_complaint_priority
	{
		[Key]
		public long pk_priority_id { get; set; }
		public string priority_name { get; set; }
	}
}
