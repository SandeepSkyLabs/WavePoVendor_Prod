using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.device
{
    public class VahanActivationRequestModel
    {
        public long Id { get; set; }
        public int FkManufacturerId { get; set; }
        public int FkDistributorId { get; set; }
        public int FkDealerId { get; set; }
        public long FkDeviceId { get; set; }
        public int FkStateId { get; set; }
        public int FkRtoId { get; set; }
        public int FkStateBackendMap { get; set; }
        public string? PermitHolderName { get; set; }
        public string? PermitHolderMobile { get; set; }
        public string? PermitHolderAddress { get; set; }
        public string? PermitHolderAadhar { get; set; }
        public int FkRegistrationType { get; set; }
        public string? VehicleNo { get; set; }
        public int VehicleMfgYear { get; set; }
        public string? VehicleChassisNo { get; set; }
        public string? VehicleEngineNo { get; set; }
        public string? VehicleMake { get; set; }
        public string? VehicleModel { get; set; }
		public string? RcDocument { get; set; } = "";
		public string? AadharDocument { get; set; } = "";
        public string? FkCreatedBy { get; set; }
        public DateTime LastUpdateOn { get; set; }
        public DateTime CreationTime { get; set; }

        public string? CustomerName { get; set; }
        public string? Uid { get; set; }
        public string? Imei { get; set; }
        public string? Iccid { get; set; }
        public string? BackendName { get; set; }
        public string?	 RtoName { get; set; }
        public string? ArsStatus { get; set; }
        
        public string? ArValue { get; set; }

		public string? StateName { get; set; }
		public string? RtoCode { get; set; }

		public string? OrgName { get; set; }
		public string? OrgAddress { get; set; }


        public string? manufacture_name { get; set; }
        public string? distributor_name { get; set; }
        public string? dealer_name { get; set; }

        public popup_device_model device_model { get; set; }
		public popup_sim_model sim_model { get; set; }
		public popup_vehicle_model vehicle_model { get; set; }
		public popup_customer_model customer_model { get; set; }

		public vahan_ar_status_model ar_status_model { get; set; }
		public vahan_ar_certificate_model ar_certificate_model { get; set; }
		public vahan_oemfitmentcertificatedetails_model ar_oemfitcertificate_model { get; set; }


		public int? fk_owner_id { get; set; } = 0;

    }


    public class popup_device_model
    {
		public string uid { get; set; }
		public string imei { get; set; }
		public string iccid { get; set; }
		public string vuid { get; set; }
	}

	public class popup_sim_model
	{
		public long sim_id { get; set; }
		public int? fk_product_id { get; set; }
		public string iccid { get; set; }

		public string? first_imsi { get; set; }
		public string? first_sim { get; set; }
		public string? first_tsp { get; set; }
		public string? first_status { get; set; }
		public string? second_imsi { get; set; }
		public string? second_sim { get; set; }
		public string? second_tsp { get; set; }
		public string? card_state { get; set; }
		public string? card_status { get; set; }
		public DateTime? alloted_date { get; set; }
		public DateTime? activated_date { get; set; }
		public DateTime? valid_till_date { get; set; }
		
	}

	public class popup_vehicle_model
	{
		public string VehicleNo { get; set; }
		public string VehicleMake { get; set; }
		public string VehicleModel { get; set; }
		public int VehicleMfgYear { get; set; }
		public string VehicleChassisNo { get; set; }
		public string VehicleEngineNo { get; set; }
		

	}

	public class popup_customer_model
	{
		public string PermitHolderName { get; set; }
		public string PermitHolderMobile { get; set; }
		public string PermitHolderAddress { get; set; }
		public string PermitHolderAadhar { get; set; }


	}

	public class vahan_ar_status_model
	{
		
		public long id { get; set; }
		public long fk_ar_id { get; set; }
		public int fk_status { get; set; }
		public string? comment { get; set; }
		public DateTime creation_time { get; set; }
		public DateTime last_update_time { get; set; }
	}

	public class vahan_ar_certificate_model
	{
		
		public long id { get; set; }
		public long fk_ar_id { get; set; }
		public string? backend_certificate { get; set; }
		public string? vahan_certificate { get; set; }
		public DateTime creation_time { get; set; }
		public DateTime last_update_on { get; set; }
	}

	public class vahan_oemfitmentcertificatedetails_model
	{
		
		public long id { get; set; }
		public long fk_ar_id { get; set; }
		public DateTime? calibration_date { get; set; }
		public DateTime? recalibration { get; set; }
		public int? panic_count { get; set; }
		public string? invoice_no { get; set; }
		public DateTime? invoice_date { get; set; }
		public string? device_image { get; set; }
		public string? vehicle_image { get; set; }
		public string? fitment_image { get; set; }
		public DateTime creation_time { get; set; }
		public DateTime last_update_time { get; set; }

        public DateTime? Installation_date { get; set; }
        public string? type_tac_no { get; set; }
    }


}
