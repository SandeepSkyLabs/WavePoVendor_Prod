using WavePoApiSln.Data;
using WavePoApiSln.Models.GST;

namespace WavePoApiSln.Models.Device_Sub_Category
{
	public class device_subcategory_view_model
	{
		public long pk_device_subcategory_id { get; set; }
		public long fk_device_category_id { get; set; }
		public string device_subcategory_name { get; set; }
		public int IsDeleted { get; set; }
		public string device_category_name { get; set; }

		public bool isState { get; set; } = false;
		public bool isPlan { get; set; } = false;

		public decimal device_price { get; set; }
		public long fk_gst_id { get; set; }

		public Master_GST? gstlsit { get; set; }
	}
}
