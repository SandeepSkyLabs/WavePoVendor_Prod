namespace WavePoApiSln.Models.Device_Service
{
	public class ServiceRequestItemList
	{
		public long pk_device_request_subid { get; set; }
		public int fk_device_id { get; set; }
		public long fk_service_id { get; set; }
		public DateTime creation_date { get; set; } 
		public long fk_device_request_id { get; set; }


		public string uid { get; set; }
		public string imei { get; set; }
		public string iccid { get; set; }
	}
}
