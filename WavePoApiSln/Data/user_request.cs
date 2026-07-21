using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class user_request
	{
		[Key]
		public long pk_request_id { get; set; }
		public long fk_category_id { get; set; }
		public long fk_subcategory_id { get; set; }
		public long fk_plan_id { get; set; }
		public int request_qty { get; set; } = 0;
		public string Remarks { get; set; }
		public DateTime created_date { get; set; }
		public int created_by { get; set; }
		public int request_status { get; set; }
		public int fk_state_id { get; set; }
		public int? parent_id { get; set; }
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

		public long fk_payment_status_id { get; set; } = 0;
	}
}
