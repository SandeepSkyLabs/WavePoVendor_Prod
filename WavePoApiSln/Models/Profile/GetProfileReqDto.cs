using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Profile
{
	public class GetProfileReqDto
	{
		[Required]
		public int EmpId { get; set; }
	}
}
