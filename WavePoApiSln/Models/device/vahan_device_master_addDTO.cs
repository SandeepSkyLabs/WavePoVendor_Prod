namespace WavePoApiSln.Models.device
{
    public class vahan_device_master_addDTO
    {
       
        public string? uid { get; set; }
        public string? imei { get; set; }
        public string? iccid { get; set; }
        public string? ref_no { get; set; }
        public int fk_manufacture_id { get; set; }
        public int? fk_device_type_id { get; set; }
        public int? fk_device_make_id { get; set; } = 0;
        public int? fk_device_model_id { get; set; } = 0;
        public int? fk_sim_type_id { get; set; }
        public int? fk_vahan_backend_id { get; set; } = 0;
		public string? remarks { get; set; } = string.Empty;

    }


	public class vahan_device_master_MainDTO
	{

		public int? device_count { get; set; }
		public int? device_request { get; set; }

		public int? IsRequestSend { get; set; }

		public List<vahan_device_master_SubDTO> list { get; set; }

	}

	public class vahan_device_master_SubDTO
	{

		public string uid { get; set; }
		public string imei { get; set; }
		public string iccid { get; set; }
		public int fk_manufacture_id { get; set; }
		public int? fk_device_type_id { get; set; }

		public int? device_status_id { get; set; }
		public string? device_status { get; set; }

	}
}
