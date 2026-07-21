namespace WavePoApiSln.Models.Support
{
	public class member_group_map_ViewDto
	{

		public long map_id { get; set; }
		public int member_id { get; set; }
		public long support_group_id { get; set; }

		public string member_name { get; set; }
		public string support_group_name { get; set; }
	}
}
