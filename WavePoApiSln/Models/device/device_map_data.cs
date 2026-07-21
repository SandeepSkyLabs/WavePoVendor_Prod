namespace WavePoApiSln.Models.device
{
	public class device_map_data
	{
		public long RequestId { get; set; }
		public int PartyId { get; set; }
		public List<device_list> Device { get; set; }
	}

	public class device_list
	{
		public long device_Id { get; set; }
	}

}
