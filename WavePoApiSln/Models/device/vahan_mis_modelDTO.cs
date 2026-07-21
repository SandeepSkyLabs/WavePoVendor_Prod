namespace WavePoApiSln.Models.device
{
	public class vahan_mis_modelDTO
	{
		
		public long fk_ar_id { get; set; }
		public DateTime? calibration_date { get; set; }
		public DateTime? recalibration { get; set; }
		public int? panic_count { get; set; }
		public string? invoice_no { get; set; }
		public DateTime? invoice_date { get; set; }

        public DateTime? Installation_date { get; set; }
        public string? type_tac_no { get; set; }

    }
}
