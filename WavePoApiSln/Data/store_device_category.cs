using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class store_device_category
	{
		[Key]
		public long pk_device_category_id { get; set; }
		public string device_category_name { get; set; }
		public DateTime? created_date { get; set; }
		public DateTime? updated_date { get; set; }
		public DateTime? deleted_date { get; set; }
		public int IsDeleted { get; set; }
	}
}
