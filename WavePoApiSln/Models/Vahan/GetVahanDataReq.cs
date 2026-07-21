using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Vahan
{
	public class GetVahanDataReq
	{
		[Required]
		public int ClientId { get; set; } = 0;
		[Required]
		public int ParentId { get; set; } = 0;

		[Required]
		public DateTime FromDate { get; set; }
		[Required]
		public DateTime ToDate { get; set; }
	}
}
