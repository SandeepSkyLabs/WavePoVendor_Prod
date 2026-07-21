using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class user_wallet_transactions
	{
		[Key]
		public Guid transaction_id { get; set; } = Guid.NewGuid();
		public Guid wallet_id { get; set; }
		public string transaction_type { get; set; }
		public decimal amount { get; set; }
		public string description { get; set; }
		public DateTime transaction_time { get; set; }
		public int post_by { get; set; } = 0;
		public string transaction_status { get; set; } = "PENDING";// for razor pay payment status
		public Guid? activation_request_id { get; set; }

        public int? posted_by { get; set; } = 0;
		public DateTime? posted_date { get; set; }=DateTime.Now;
        public string? entry_status { get; set; } = "PENDING";

        public int? action_by { get; set; } = 0;
        public DateTime? action_date { get; set; }
        public string? razorpay_key { get; set; } =string.Empty;
        public int? receiver_user_id { get; set; } = 0;
        



    }
}
