namespace WavePoApiSln.Models.Vahan
{
	public class VahanDeviceInfoViewModel
	{
		public int DeviceId { get; set; }
		public string Uid { get; set; }
		public string Imei { get; set; }
		public string Iccid { get; set; }
		public int? ManufactureId { get; set; }
		public int? DeviceTypeId { get; set; }

		public string VahanSno { get; set; }
		public string VahanString { get; set; }

		public string FirstSim { get; set; }
		public string SecondSim { get; set; }
		public string FirstTsp { get; set; }
		public string CardStatus { get; set; }
		public string CardState { get; set; }
		public DateTime? ActivatedDate { get; set; }
		public DateTime? ValidTillDate { get; set; }

		public string IntegratorName { get; set; }
		public string DeviceSubcategoryName { get; set; }
		public string FirstName { get; set; }

		public VahanActivationRequestInfo vahanActivationRequestInfo { get; set; }
	}



	public class VahanActivationRequestInfo
	{
		public int DealerId { get; set; }
		public int StateId { get; set; }
		public int RtoId { get; set; }
		public int? StateBackendMap { get; set; }

		public string PermitHolderName { get; set; }
		public string PermitHolderMobile { get; set; }

		public string VehicleNo { get; set; }
		public string VehicleMfgYear { get; set; }
		public string VehicleChassisNo { get; set; }
		public string VehicleEngineNo { get; set; }
		public string VehicleMake { get; set; }
		public string VehicleModel { get; set; }

		public string RcDocument { get; set; }
		public string AadharDocument { get; set; }

		public string BackendCertificate { get; set; }
		public string VahanCertificate { get; set; }

		public string FitmentImage { get; set; }
		public string DeviceImage { get; set; }
		public string VehicleImage { get; set; }


		public string? planName { get; set; }
		public string? version { get; set; }
		public string? registration { get; set; }
		public string? sosButton { get; set; }
		public string? detailsFetched { get; set; }
		public string? image_1 { get; set; }
		public string? image_2 { get; set; }

		public string? tracking_Created_On { get; set; }
		public string? rtoCode { get; set; }



	}




}
