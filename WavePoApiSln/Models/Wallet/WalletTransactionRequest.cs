namespace WavePoApiSln.Models.Wallet
{
    public class WalletTransactionRequest
    {
        public int customerId { get; set; }
        public string Search { get; set; }
        public string filter_key { get; set; } = "PENDING";
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }
}
