using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class PaymentDetails
	{
		[Key]
		public string? Id { get; set; }
		public string? Entity { get; set; }
		public decimal?	 Amount { get; set; }
		public string? Currency { get; set; }
		public string? PStatus { get; set; }
		public string? OrderId { get; set; }
		public string? InvoiceId { get; set; }
		public bool? International { get; set; }
		public string? Method { get; set; }
		public decimal? AmountRefunded { get; set; }
		public string? RefundStatus { get; set; }
		public bool? Captured { get; set; }
		public string? PDescription { get; set; }
		public string? CardId { get; set; }
		public string? Bank { get; set; }
		public string? Wallet { get; set; }
		public string? Vpa { get; set; }
		public string? Email { get; set; }
		public string? Contact { get; set; }
		public decimal? Fee { get; set; }
		public decimal? Tax { get; set; }
		public string? ErrorCode { get; set; }
		public string? ErrorDescription { get; set; }
		public string ErrorSource { get; set; }
		public string? ErrorStep { get; set; }
		public string? ErrorReason { get; set; }
		public string? Rrn { get; set; }
		public long? CreatedAt { get; set; }
		public string? PProvider { get; set; }
		public string? UpiVpa { get; set; }
		public string? Reward { get; set; }
		public string? PTransaction { get; set; }
	}
}
