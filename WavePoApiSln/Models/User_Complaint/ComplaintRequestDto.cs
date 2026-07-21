namespace WavePoApiSln.Models.User_Complaint
{
	public class ComplaintRequestDto
	{
		
		public long fk_complaint_category_id { get; set; }
		public long fk_ref_id { get; set; }
		public string ref_value { get; set; }
		public string complaint_description { get; set; }		
		public int fk_client_id { get; set; }		
		public int fk_complaint_priority { get; set; }
	}
}
