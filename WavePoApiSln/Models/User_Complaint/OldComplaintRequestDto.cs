namespace WavePoApiSln.Models.User_Complaint
{
	public class OldComplaintRequestDto
	{

		public long fk_complaint_id { get; set; }
		public string action_description { get; set; }
		public int log_by { get; set; }
		public int is_closed { get; set; }
	
	}
}
