using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.User_Complaint
{
	public class assignComplaintDto
	{
		[Required]
		public long pk_complaint_id { get; set; }

		[Required]
		public int fk_assign_emp_id { get; set; }

		public string action_description { get; set; }
		[Required]
		public int log_by { get; set; }

	}
}
