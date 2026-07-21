using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class user_complaint
	{
		[Key]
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
		public int is_closed { get; set; } = 0;
		public int fk_client_id { get; set; } = 0;
		public int fk_parent_id { get; set; } = 0;
		public int fk_assign_emp_id { get; set; } = 0;
		public DateTime? assign_emp_datetime { get; set; }
		public DateTime? is_closed_datetime { get; set; }
		public int fk_complaint_priority { get; set; }
	}
}
