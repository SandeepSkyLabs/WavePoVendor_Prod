namespace WavePoApiSln.Models.User_Complaint
{
	public class GetComplaintViewDto
	{
		public long pk_complaint_id { get; set; }
		public long fk_complaint_category_id { get; set; }
		public long fk_ref_id { get; set; }
		public string ref_value { get; set; }
		public string complaint_description { get; set; }
		public long fk_complaint_status_id { get; set; }
		public DateTime complaint_datetime { get; set; } = DateTime.Now;
		public int complaint_by { get; set; }
		public int last_updated_by { get; set; }
		public DateTime? last_updated_date { get; set; }
		public int is_closed { get; set; } 
		public int fk_client_id { get; set; } 
		public int fk_parent_id { get; set; } 
		public int fk_assign_emp_id { get; set; } 
		public DateTime? assign_emp_datetime { get; set; }
		public DateTime? is_closed_datetime { get; set; }
		public int fk_complaint_priority { get; set; }

		public string complaint_category_name { get; set; }
		public string ref_name { get; set; }
		public string complaint_status_name { get; set; }
		public string complaint_by_name { get; set; }
		public string client_name { get; set; }
		public string parent_name { get; set; }
		public string assign_emp_name { get; set; }
		public string complaint_priority_name { get; set; }

		public List<ComplaintLog>? logs { get; set; }
	}

	public class ComplaintLog
	{

		public long pk_complaint_log_id { get; set; }
		public long fk_complaint_id { get; set; }
		public string action_description { get; set; }
		public long fk_complaint_status_id { get; set; }
		public int log_for { get; set; }
		public int log_by { get; set; }
		public DateTime log_datetime { get; set; }

		public string responseFrom { get; set; }


	}
}
