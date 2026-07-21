namespace WavePoApiSln.Models.Request
{
	public class RequestDeviceViewDto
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

		public string GST_NAME { get; set; }
		public string HSN_CODE { get; set; }
		public decimal CGST { get; set; }
		public decimal SGST { get; set; }
		public decimal IGST { get; set; }


		public string party_name { get; set; }


	}

	
}
