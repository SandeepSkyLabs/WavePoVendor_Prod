namespace WavePoApiSln.Models.device
{
    public class vahan_device_sim_model
    {
        public int device_id { get; set; }
        public string uid { get; set; }
        public string imei { get; set; }
        public string iccid { get; set; }
        public int? fk_manufacture_id { get; set; }
      
        public int? fk_device_type_id { get; set; }

        public string vahan_sno { get; set; }
        public string vahan_string { get; set; }
        public string integrator_name { get; set; }       
        public string? first_sim { get; set; }
        public string? first_tsp { get; set; }    
       
        public string? second_sim { get; set; }
        public string? second_tsp { get; set; }     
        public string? card_state { get; set; }
        public string? card_status { get; set; }
        public DateTime? alloted_date { get; set; }
        public DateTime? activated_date { get; set; }
        public DateTime? valid_till_date { get; set; }

		public string? sim_duration { get; set; }



	}


	public class vahan_device_sim_modelV2
	{
		public int device_id { get; set; }
		public string uid { get; set; }
		public string imei { get; set; }
		public string iccid { get; set; }
		public int? fk_manufacture_id { get; set; }

		public int? fk_device_type_id { get; set; }

		public string vahan_sno { get; set; }
		public string vahan_string { get; set; }
		public string integrator_name { get; set; }
		public string? first_sim { get; set; }
		public string? first_tsp { get; set; }

		public string? second_sim { get; set; }
		public string? second_tsp { get; set; }
		public string? card_state { get; set; }
		public string? card_status { get; set; }
		public DateTime? alloted_date { get; set; }
		public DateTime? activated_date { get; set; }
		public DateTime? valid_till_date { get; set; }

		public string? sim_duration { get; set; }


		public int? delaerId { get; set; }
		public string? delaerName { get; set; }



	}

}
