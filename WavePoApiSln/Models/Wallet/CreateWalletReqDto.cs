using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Wallet
{
	public class CreateWalletReqDto
	{
		[Required]
		public int employee_id { get; set; }
	}
}
