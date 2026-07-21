namespace WavePoApiSln.Models.Request
{
	public class GetRequestDashboardDto
	{
		public int Pending { get; set; }
		public int Processing { get; set; }
		public int Dispatched { get; set; }
		public int Rejected { get; set; }
		public List<GetRequestViewDto> RequestList { get; set; }
	}
}
