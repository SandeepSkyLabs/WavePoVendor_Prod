namespace WavePoApiSln.Models.GST
{
	public class GSTViewDto
	{
		public long Pk_gst_id { get; set; }
		public string GST_NAME { get; set; }
		public string HSN_CODE { get; set; }
		public decimal CGST { get; set; }
		public decimal SGST { get; set; }
		public decimal IGST { get; set; }
		public DateTime EFF_DATE { get; set; }
	}
}
