namespace WavePoApiSln.Models.Invoice
{
	public class GenerateInvoiceDto
	{
		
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
		public long created_by { get; set; }		
		public long shipping_id { get; set; }
		//public string invoice_no { get; set; }
		public bool is_intra_state { get; set; } = false;
		public SubInvoice SubInvoice { get; set; }
		public List<InvoiceProductList> ProductList { get; set; }
	}

	public class SubInvoice
	{
		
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
		//public long created_by { get; set; }
	}

	public class InvoiceProductList
	{
		public long customer_id { get; set; }
		public long product_id { get; set; }

	}


	public class ProductList
	{
	
		public long product_id { get; set; }

	}


	public class ItemIssueDto
	{
		public long request_id { get; set; }
		public long customer_id { get; set; }
		public int Issued_by { get; set; }
		public List<ProductList> ItemList { get; set; }

	}
}
