namespace WavePoApiSln.Models.Request
{
	public class GetRequestViewDto
	{
		public long pk_request_id { get; set; }
		public long fk_category_id { get; set; }
		public long fk_subcategory_id { get; set; }
		public long fk_plan_id { get; set; }
		public int request_qty { get; set; }
		public string Remarks { get; set; }
		public DateTime created_date { get; set; }
		public int created_by { get; set; }
		public int request_status { get; set; }
		public string CategoryName { get; set; }
		public string SubCategoryName { get; set; }
		public string PlanName { get; set; }
		public string Status_Name { get; set; }

		public int fk_state_id { get; set; }
		public string state_name { get; set; }


		public int? parent_id { get; set; }

		public string? parent_name { get; set; }
		public string? party_name { get; set; }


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

		public string shipping_address { get; set; }
		public string payment_mode { get; set; }	
		public string payment_status { get; set; }
		public int Receive_qty { get; set; }


		public int? varify_status_id { get; set; } = 1;
		public int? varify_by { get; set; }
		public DateTime? verify_date { get; set; }

		public string? varify_status_Name { get; set; }

		public int balance_qty { get; set; }

	}
}
