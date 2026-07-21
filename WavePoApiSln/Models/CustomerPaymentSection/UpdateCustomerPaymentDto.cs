namespace WavePoApiSln.Models.CustomerPaymentSection
{
    public class UpdateCustomerPaymentDto
    {
        public Guid transactionId { get; set; }
        public string payment_status { get; set; } = string.Empty;
        public string? gateway_name { get; set; }
        public string? payment_id { get; set; }
        public string? order_id { get; set; }
        public string? gateway_status { get; set; }
        public string? signature { get; set; }
        public string? raw_response { get; set; }
    }
}
