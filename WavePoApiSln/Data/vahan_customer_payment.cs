using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_customer_payment
    {
        [Key]
        public Guid pk_pay_transaction_id { get; set; }
        public long fk_from_customer_id { get; set; }
        public string payment_mode { get; set; }="online";
        public decimal amount { get; set; }
        public string payment_status { get; set; }= "pending";
        public string? gateway_name { get; set; } = string.Empty;
        public string? payment_id { get; set; } = string.Empty;
        public string? order_id { get; set; } = string.Empty;
        public string? gateway_status { get; set; } = string.Empty;
        public string? signature { get; set; } = string.Empty;
        public string? raw_response { get; set; } = string.Empty;
        public long fk_to_customer_id { get; set; }
        public string? to_razor_pay_code { get; set; }= string.Empty;
        public DateTime? payment_posted_on { get; set; }
        public long created_by { get; set; }
        public DateTime? created_datetime { get; set; }=DateTime.Now;
        public bool? deleted { get; set; }=false;
    }
}
