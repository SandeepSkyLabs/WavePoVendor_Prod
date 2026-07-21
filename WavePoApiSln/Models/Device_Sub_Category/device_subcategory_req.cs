using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Device_Sub_Category
{
	public class device_subcategory_req
	{
		[Required]
		public long fk_device_category_id { get; set; }
	}
}
