using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Device_Category
{
	public class device_category_add
	{
		[Required]
		public string device_category_name { get; set; }
		
	}
}
