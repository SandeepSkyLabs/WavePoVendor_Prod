namespace WavePoApiSln.Models.Sales
{
    public class Generate_PO_DTO
    {
        
        public string po_no { get; set; }
        public DateTime order_date { get; set; }
        public int fk_product_id { get; set; }

        public int fk_from_parent_id { get; set; }
        public int fk_to_dealer_id { get; set; }
        public decimal rate { get; set; }
        public int quantity { get; set; }
        public decimal tax { get; set; }
        public string invoice_no { get; set; } 
        public string remarks { get; set; }
        public int fk_sales_manager_id { get; set; }
      
      

    }

	public class Generate_PO_V2_DTO
	{

		public string po_no { get; set; }
		public DateTime order_date { get; set; }
		public int fk_product_id { get; set; }
	
		public decimal rate { get; set; }
		public int quantity { get; set; }
		public decimal tax { get; set; }
		public string invoice_no { get; set; }
		public string remarks { get; set; }
		public int fk_parent_id { get; set; }
		public int fk_client_id { get; set; }



	}

	public class Generate_PO_V2_Edit_DTO
	{

		public long pk_order_header_id { get; set; }
		public string po_no { get; set; }
		public DateTime order_date { get; set; }
		public int fk_product_id { get; set; }

		public decimal rate { get; set; }
		public int quantity { get; set; }
		public decimal tax { get; set; }
		public string invoice_no { get; set; }
		public string remarks { get; set; }
		public int fk_parent_id { get; set; }
		public int fk_client_id { get; set; }



	}
}
