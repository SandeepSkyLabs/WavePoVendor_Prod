namespace WavePoApiSln.Models.Request
{
	public class order_detail
	{
		public long fk_order_header_id { get; set; }
		public int order_for { get; set; }
		public DateTime IssueDate { get; set; }
		public long fk_request_id { get; set; }
		public int Issued_by { get; set; }
		public int? fk_device_type_id { get; set; }
		public string DeviceSubcategoryName { get; set; }
		public int NetDevice { get; set; }
		public string PartyName { get; set; }
		public string IssuerName { get; set; }

		public List<order_Sub_detail>? order_Sub_Details { get; set; }
	}


	public class order_Sub_detail
	{
		public long FkDeviceId { get; set; }
		public string Uid { get; set; }
		public string Imei { get; set; }
		public string Iccid { get; set; }
		public string VahanSno { get; set; }
		public string? FirstSim { get; set; }
		public string SecondSim { get; set; }
		
	}
}
