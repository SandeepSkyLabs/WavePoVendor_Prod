namespace WavePoApiSln.Models.Wallet
{
    public class WalletTransactionVM
    {
        public Guid transaction_id { get; set; }
        public Guid wallet_id { get; set; }
        public string transaction_status { get; set; }
        public decimal amount { get; set; }
        public string description { get; set; }
        public DateTime transaction_time { get; set; }

        public int post_by { get; set; }
        public int posted_by { get; set; }
        public DateTime? posted_date { get; set; }

        public string entry_status { get; set; }
        public int? action_by { get; set; }
        public DateTime? action_date { get; set; }

        public string razorpay_key { get; set; }
        public int receiver_user_id { get; set; }

        public string FirstName { get; set; }
        public string OrgName { get; set; }
    }
}
