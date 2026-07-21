using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Vahan
{
	public class GetVahanSearch
	{
		[Required(ErrorMessage ="Enter Valid Input")]
		public string search_string { get; set; }
	}
}
