using WavePoApiSln.Models.Request;

namespace WavePoApiSln.Models.Device_Service
{
	public class GetServiceDashboardDto
	{
		public int Pending { get; set; }
		public int Processing { get; set; }
		public int Dispatched { get; set; }
		public int Rejected { get; set; }
		public List<GetServiceViewDto> ServiceList { get; set; }
	}
}
