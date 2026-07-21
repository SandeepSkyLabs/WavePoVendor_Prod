namespace WavePoApiSln.Models.Request
{
	public class CreateRequestDto
	{
		
		//public long fk_category_id { get; set; }
		public long fk_subcategory_id { get; set; }
		public long fk_plan_id { get; set; }
		public int fk_state_id { get; set; }
		public int request_qty { get; set; }
		public string Remarks { get; set; }	
		public int created_by { get; set; }
		
		public long fk_shiping_id { get; set; }
		public long fk_payment_mode_id { get; set; }
		public decimal item_rate { get; set; } = 0;
		public decimal amount { get; set; } = 0;
		public decimal cgst { get; set; } = 0;
		public decimal sgst { get; set; } = 0;
		public decimal igst { get; set; } = 0;
		public decimal tax { get; set; } = 0;
		public decimal net_amount { get; set; } = 0;
		public decimal rounding { get; set; } = 0;
		public decimal bill_amount { get; set; } = 0;

		public customer_payment_reqv2 paymentInfo { get; set; }	
	}



	public class CreateServiceDto
	{

		//public long fk_category_id { get; set; }
		public long pk_service_id { get; set; }
		
		public int request_qty { get; set; }
		public string Remarks { get; set; }
		public int created_by { get; set; }
	
		public long fk_payment_mode_id { get; set; }
		public decimal item_rate { get; set; } = 0;
		public decimal amount { get; set; } = 0;
		public decimal cgst { get; set; } = 0;
		public decimal sgst { get; set; } = 0;
		public decimal igst { get; set; } = 0;
		public decimal tax { get; set; } = 0;
		public decimal net_amount { get; set; } = 0;
		public decimal rounding { get; set; } = 0;
		public decimal bill_amount { get; set; } = 0;

		public customer_payment_reqv2 paymentInfo { get; set; }
	}



	public class CreateRequestV3Dto
	{

		//public long fk_category_id { get; set; }
		public long fk_subcategory_id { get; set; }
		public long fk_plan_id { get; set; }
		public int fk_state_id { get; set; }
		public int request_qty { get; set; }
		public string Remarks { get; set; }
		public int created_by { get; set; }
		public long fk_shiping_id { get; set; }

	}

	public class CreateRequestInvoiceV3Dto
	{

		public long pk_request_id { get; set; }
		public int CreatedBy { get; set; }
		public decimal item_rate { get; set; } = 0;
		public decimal amount { get; set; } = 0;
		public decimal cgst { get; set; } = 0;
		public decimal sgst { get; set; } = 0;
		public decimal igst { get; set; } = 0;
		public decimal tax { get; set; } = 0;
		public decimal net_amount { get; set; } = 0;
		public decimal rounding { get; set; } = 0;
		public decimal bill_amount { get; set; } = 0;

		
	}


	public class CreateRequestPaymentV3Dto
	{
		public long pk_request_id { get; set; }

		//public long fk_category_id { get; set; }
		//public long fk_subcategory_id { get; set; }
		//public long fk_plan_id { get; set; }
		//public int fk_state_id { get; set; }
		//public int request_qty { get; set; }
		//public string Remarks { get; set; }
		public int created_by { get; set; }

		//public long fk_shiping_id { get; set; }
		public long fk_payment_mode_id { get; set; }
		//public decimal item_rate { get; set; } = 0;
		//public decimal amount { get; set; } = 0;
		//public decimal cgst { get; set; } = 0;
		//public decimal sgst { get; set; } = 0;
		//public decimal igst { get; set; } = 0;
		//public decimal tax { get; set; } = 0;
		//public decimal net_amount { get; set; } = 0;
		//public decimal rounding { get; set; } = 0;
		//public decimal bill_amount { get; set; } = 0;

		public customer_payment_reqv2 paymentInfo { get; set; }
	}
}
