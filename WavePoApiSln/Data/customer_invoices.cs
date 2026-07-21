using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class customer_invoices
	{
		[Key]
		public long invoice_id { get; set; }
		public long customer_id { get; set; }
		public DateTime invoice_date { get; set; }
		public decimal gross_amount { get; set; }
		public decimal total_discount { get; set; }
		public decimal total_amount { get; set; }
		public decimal cgst_amount { get; set; }
		public decimal sgst_amount { get; set; }
		public decimal igst_amount { get; set; }
		public decimal total_tax_amount { get; set; }
		public decimal net_amount { get; set; }
		public bool is_intra_state { get; set; }
		public DateTime created_date { get; set; }
		public long created_by { get; set; }
		public decimal invoice_discount { get; set; }
		public decimal final_amount { get; set; }
		public int? customer_state_id { get; set; }
		public string invoice_no { get; set; }

		public long shipping_id { get; set; }
	}
}
