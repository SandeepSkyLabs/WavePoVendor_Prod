using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Vahan
{
	public class GetVahanSubDataReq
	{
		[Required]
		public int ClientId { get; set; } = 0;
		[Required]
		public long FkRequestId { get; set; } = 0;

		
	}
}
