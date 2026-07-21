using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Common
{
	public class PlanRequestDto
	{
		[Required]
		public int state_Id { get; set; }
	}
}
