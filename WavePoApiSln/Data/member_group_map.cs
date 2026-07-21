using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class member_group_map
	{
		[Key]
		public long map_id { get; set; }
		public int member_id { get; set; }
		public long support_group_id { get; set; }
	}
}
