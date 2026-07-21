namespace WavePoApiSln.Data
{
	public class PaymentGatewayInfos
	{
		public Guid Id { get; set; } = Guid.NewGuid();
		public Guid TransactionId { get; set; }
		public string GatewayName { get; set; }
		public string PaymentId { get; set; }
		public string OrderId { get; set; }
		public string Status { get; set; }
		public string Signature { get; set; }
		public string RawResponse { get; set; }
		public DateTime CreatedAt { get; set; }
        public string? razorpay_key { get; set; } = string.Empty;
    }
}
