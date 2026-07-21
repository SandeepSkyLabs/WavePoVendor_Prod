namespace WavePoApiSln.Models.Wallet
{
	public class PaymentGatewayInfoDto
	{
		public string? GatewayName { get; set; }
		public string? PaymentId { get; set; }
		public string? OrderId { get; set; }
		public string? Status { get; set; }
		public string? Signature { get; set; }
		public string? RawResponse { get; set; }

     

    }
}
