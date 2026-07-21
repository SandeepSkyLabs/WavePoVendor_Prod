using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Device_Category
{
	public class device_category_edit
	{
		[Required]
		public long pk_device_category_id { get; set; }
		[Required]
		public string device_category_name { get; set; }
		
	}
}
