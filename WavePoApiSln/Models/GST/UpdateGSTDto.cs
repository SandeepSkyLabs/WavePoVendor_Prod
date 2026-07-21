using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.GST
{
	public class UpdateGSTDto
	{

		[Required]
		public long Pk_gst_id { get; set; }

		[Required]
		public string GST_NAME { get; set; }
		[Required]
		public string HSN_CODE { get; set; }
		[Required]
		public decimal CGST { get; set; }
		[Required]
		public decimal SGST { get; set; }
		[Required]
		public decimal IGST { get; set; }
		[Required]
		public DateTime EFF_DATE { get; set; }
	}
}
