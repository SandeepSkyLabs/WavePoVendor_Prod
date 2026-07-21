using DocumentFormat.OpenXml.ExtendedProperties;
using System.Text.Json.Serialization;

namespace WavePoApiSln.Models.Request
{
	
	public class PaymentResponse
	{
		public string? id { get; set; }
		public string? entity { get; set; }
		public decimal? amount { get; set; }
		public string? amount_captured { get; set; }
		public string? currency { get; set; }
		public string? status { get; set; }
		public string? order_id { get; set; }
		public string? invoice_id { get; set; }
		public bool? international { get; set; }
		public string? method { get; set; }
		public decimal? amount_refunded { get; set; }
		public string? refund_status { get; set; }
		public bool? captured { get; set; }
		public string? description { get; set; }
		public string? card_id { get; set; }
		public string? bank { get; set; }
		public string? wallet { get; set; }
		public string? vpa { get; set; }
		public string? email { get; set; }
		public string? contact { get; set; }

		[JsonIgnore]
		public Notes notes { get; set; }
		public decimal? fee { get; set; } = 0;
		public decimal? tax { get; set; }
		public string? error_code { get; set; }
		public string? error_description { get; set; }
		public string? error_source { get; set; }
		public string? error_step { get; set; }
		public string? error_reason { get; set; }
		public AcquirerData acquirer_data { get; set; }
		public int? created_at { get; set; }
		public string? provider { get; set; }
		public Upi upi { get; set; }
		public string? reward { get; set; }
	}

	public class AcquirerData
	{
		public string rrn { get; set; }
	}

	public class Upi
	{
		public string payer_account_type { get; set; }
		public string vpa { get; set; }
	}

	public class Notes
	{
		public string? address { get; set; }
	}
}
