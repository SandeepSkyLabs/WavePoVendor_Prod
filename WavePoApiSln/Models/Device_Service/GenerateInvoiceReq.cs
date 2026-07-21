namespace WavePoApiSln.Models.Device_Service
{
	public class GenerateInvoiceReq
	{
		public long pk_device_request_id { get; set; }
		public long fk_service_id { get; set; }
		public int fk_client_id { get; set; }		
		public int invoice_request { get; set; }
		public decimal item_rate { get; set; } 
		public decimal amount { get; set; }
		public decimal cgst { get; set; }
		public decimal sgst { get; set; } 
		public decimal igst { get; set; } 
		public decimal tax { get; set; } 
		public decimal net_amount { get; set; } 
		public decimal rounding { get; set; } 
		public decimal bill_amount { get; set; }

		public string? invoice_remarks { get; set; }

		public decimal cgst_per { get; set; } 
		public decimal sgst_per { get; set; } 
		public decimal igst_per { get; set; }

		public int isIntraGST { get; set; }

		public string? tally_refrence_no { get; set; }


	}
}
