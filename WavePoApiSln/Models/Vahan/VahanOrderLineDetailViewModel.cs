namespace WavePoApiSln.Models.Vahan
{
	public class VahanOrderLineDetailViewModel
	{
		public long Id { get; set; }
		public long FkDeviceId { get; set; }
		public int OrderFor { get; set; }
		public long FkRequestId { get; set; }

		public string? Uid { get; set; }
		public string? Imei { get; set; }
		public string? Iccid { get; set; }

		public string? VahanSno { get; set; }
		public string? VahanString { get; set; }

		public string? IntegratorName { get; set; }

		public DateTime? ActivatedDate { get; set; }
		public DateTime? ValidTillDate { get; set; }

		public string? FirstSim { get; set; }
		public string? SecondSim { get; set; }

		public string? FirstTsp { get; set; }
		public string? SecondTsp { get; set; }

		public string? CardState { get; set; }
	}
}
