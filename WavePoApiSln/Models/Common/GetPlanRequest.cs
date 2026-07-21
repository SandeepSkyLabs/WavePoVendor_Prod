using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Common
{
	public class GetPlanRequest
	{
		[Required]
		public int fk_authority_Id { get; set; }
	}
}
