using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class store_device_subcategory
	{
		[Key]
		public long pk_device_subcategory_id { get; set; }
		public long fk_device_category_id { get; set; }
		public string device_subcategory_name { get; set; }
		public DateTime? created_date { get; set; }
		public DateTime? updated_date { get; set; }
		public DateTime? deleted_date { get; set; }
		public int IsDeleted { get; set; }
		public bool isState { get; set; } = false;
		public bool isPlan { get; set; } = false;

		public long fk_gst_id { get; set; }
		public decimal device_price { get; set; } = 0;

	}
}
