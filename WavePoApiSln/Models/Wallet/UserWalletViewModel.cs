namespace WavePoApiSln.Models.Wallet
{
    public class UserWalletViewModel
    {
        public Guid wallet_id { get; set; } 
        public int employee_id { get; set; }
        public string employee_name { get; set; }
        public decimal wallet_balance { get; set; } = 0;
        public string wallet_currency { get; set; } = "INR";
        public string wallet_status { get; set; } = "active";
        public DateTime created_at { get; set; } = DateTime.Now;
        public DateTime updated_at { get; set; } = DateTime.Now;
        public List<Wallet_transaction> Wallet_transaction { get; set; }
    }

    public class Wallet_transaction
    {

        public Guid transaction_id { get; set; } 
        public Guid wallet_id { get; set; }
        public string transaction_type { get; set; }
        public decimal amount { get; set; }
        public string description { get; set; }
        public DateTime transaction_time { get; set; }
        public string? post_by { get; set; }
        public string? wallet_holder_name { get; set; }
        public string? transaction_status { get; set; }


        public string? entry_status { get; set; }
        public int? action_by { get; set; }
        public DateTime? action_date { get; set; }

    }
}
