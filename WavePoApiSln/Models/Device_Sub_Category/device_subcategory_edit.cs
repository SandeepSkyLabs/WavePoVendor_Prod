using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Device_Sub_Category
{
	public class device_subcategory_edit
	{
		[Required]
		public long pk_device_subcategory_id { get; set; }
		[Required]
		public long fk_device_category_id { get; set; }
		[Required]
		public string device_subcategory_name { get; set; }

		public bool isState { get; set; } = false;
		public bool isPlan { get; set; } = false;
		public long fk_gst_id { get; set; }
		public decimal device_price { get; set; }
	}
}
