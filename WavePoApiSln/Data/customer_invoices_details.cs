using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class customer_invoices_details
	{
		[Key]
		public long item_id { get; set; }
		public long invoice_id { get; set; }
		public long product_id { get; set; }
		public decimal quantity { get; set; }
		public decimal unit_price { get; set; }
		public decimal net_amt { get; set; }
		public decimal discount_pct { get; set; }
		public decimal discount_amt { get; set; }
		public decimal taxable_value { get; set; }
		public decimal cgst_pct { get; set; }
		public decimal cgst_amt { get; set; }
		public decimal sgst_pct { get; set; }
		public decimal sgst_amt { get; set; }
		public decimal igst_pct { get; set; }
		public decimal igst_amt { get; set; }
		public decimal total_item_amt { get; set; }
		public string hsn_code { get; set; }
		public long fk_gst_id { get; set; }
		public DateTime created_date { get; set; }
		public long created_by { get; set; }
	}
}
