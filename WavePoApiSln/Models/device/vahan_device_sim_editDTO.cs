namespace WavePoApiSln.Models.device
{
    public class vahan_device_sim_editDTO
	{
       
       
      
        public string iccid { get; set; }
		public string? PrimaryImsi { get; set; }
		public string? PrimaryMsidn { get; set; }
        

		public string? SecondaryImsi { get; set; }
		public string? SecondaryMsidn { get; set; }
       
        public DateTime? activated_date { get; set; }
        public DateTime? valid_till_date { get; set; }
       


    }
}
