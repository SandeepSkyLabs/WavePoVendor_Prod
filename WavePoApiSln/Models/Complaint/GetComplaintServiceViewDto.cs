namespace WavePoApiSln.Models.Complaint
{
	public class GetComplaintServiceViewDto
	{
		public long pk_complaint_id { get; set; }
		public string complaint_name { get; set; }
		public string complaint_description { get; set; }
		public DateTime? created_date { get; set; }
		public DateTime? updated_date { get; set; }
		public DateTime? deleted_date { get; set; }
		public int IsDeleted { get; set; } = 0;
	}
}
