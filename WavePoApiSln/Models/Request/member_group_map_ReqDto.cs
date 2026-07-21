using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Request
{
	public class member_group_map_ReqDto
	{
		[Required]
		public int member_id { get; set; }
		[Required]
		public long support_group_id { get; set; }
	}
}
