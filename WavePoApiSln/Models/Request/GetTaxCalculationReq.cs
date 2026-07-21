using System.Reflection.Metadata.Ecma335;

namespace WavePoApiSln.Models.Request
{
	public class GetTaxCalculationReq
	{
		public int ProductId { get; set; }
		public int ShippingId { get; set; }
		public int CreatedBy { get; set; }
	}
}
