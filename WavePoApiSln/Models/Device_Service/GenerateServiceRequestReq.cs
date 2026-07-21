namespace WavePoApiSln.Models.Device_Service
{
	public class GenerateServiceRequestReq
	{
		
		public long fk_service_id { get; set; }
		public int fk_client_id { get; set; }	

		public string Remarks { get; set; }

		public List<device_request> device_Requests { get; set; }
	
		
		
	}

	public class device_request
	{		
		public int fk_device_id { get; set; }		

	}
}
