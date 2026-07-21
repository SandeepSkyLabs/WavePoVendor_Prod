using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class user_device_request
	{
		[Key]
		public long pk_device_request_id { get; set; }
		public long fk_service_id { get; set; }
		public int fk_client_id { get; set; }
		public int fk_parent_id { get; set; }
		public DateTime created_date { get; set; } = DateTime.Now;
		public int created_by { get; set; }
		
		public int last_updated_by { get; set; }
		public DateTime last_updated_date { get; set; } = DateTime.Now;
		public int net_request { get; set; } = 0;
		public int fk_request_status_id { get; set; } = 1;
		public long fk_payment_status_id { get; set; } = 1;
		public string? payment_id { get; set; }

		public string? Remarks { get; set; }


		public decimal item_rate { get; set; } = 0;
		public decimal amount { get; set; } = 0;
		public decimal cgst { get; set; } = 0;
		public decimal sgst { get; set; } = 0;
		public decimal igst { get; set; } = 0;
		public decimal tax { get; set; } = 0;
		public decimal net_amount { get; set; } = 0;
		public decimal rounding { get; set; } = 0;
		public decimal bill_amount { get; set; } = 0;


		public decimal cgst_per { get; set; } = 0;
		public decimal sgst_per { get; set; } = 0;
		public decimal igst_per { get; set; } = 0;

		public string? invoice_remarks { get; set; }

		public int isIntraGST { get; set; } = 0;

		public string? tally_refrence_no { get; set; }


	}
}
