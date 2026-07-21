namespace WavePoApiSln.Models.Wallet
{
	public class AddMoneyWalletDto
	{
		public int customer_id { get; set; }		
		public decimal credit_amount { get; set; }
		public string description { get; set; }
		public string payment_mode { get; set; } = "Offline";
		public int loginId { get; set; } = 0;
        public PaymentGatewayInfoDto infoDto { get; set; }
	}
}
