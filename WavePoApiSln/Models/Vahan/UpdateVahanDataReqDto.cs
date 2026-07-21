using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Vahan
{
	public class UpdateVahanDataReqDto
	{
		[Required(ErrorMessage = "Enter Device IMEI No")]
		public string IMEI { get; set; }
	}
}
