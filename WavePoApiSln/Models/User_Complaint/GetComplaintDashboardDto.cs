using WavePoApiSln.Models.Request;

namespace WavePoApiSln.Models.User_Complaint
{
	public class GetComplaintDashboardDto
	{
		public int Pending { get; set; }
		public int Processing { get; set; }
		public int Dispatched { get; set; }
		public int Rejected { get; set; }

		public List<GetComplaintViewDto> ComplaintList { get; set; }
	}


	public class GetComplaintDashboardV2Dto
	{
		public int Open { get; set; }
		public int Close { get; set; }


		public List<GetComplaintViewDto> ComplaintList { get; set; }
	}
}
