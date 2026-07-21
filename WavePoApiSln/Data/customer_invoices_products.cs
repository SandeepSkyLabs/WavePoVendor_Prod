using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class customer_invoices_products
	{
		[Key]
		public long customer_product_id { get; set; }
		public long invoice_id { get; set; }
		public long customer_id { get; set; }
		public long product_id { get; set; }

	}
}
