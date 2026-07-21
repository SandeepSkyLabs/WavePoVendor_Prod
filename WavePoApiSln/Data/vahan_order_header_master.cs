using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_order_header_master
    {
        [Key]
        public long pk_order_header_id { get; set; }
        public string po_no { get; set; }
        public DateTime order_date { get; set; }
        public int fk_product_id { get; set; }
        public int fk_from_manufacture_id { get; set; } = 0;
        public int fk_from_distributor_id { get; set; } = 0;
        public int fk_to_dealer_id { get; set; } = 0;
        public decimal rate { get; set; }
        public int quantity { get; set; }
        public decimal tax { get; set; }
        public string invoice_no { get; set; }
        public string? docket_no { get; set; }
        public string? delivery_status { get; set; }
        public string remarks { get; set; }
        public int fk_sales_manager_id { get; set; } = 0;
        public DateTime creation_time { get; set; }
        public DateTime last_update_on { get; set; }
		public int fk_parent_id { get; set; }
		public int fk_client_id { get; set; }
		public string auto_invoice_no { get; set; }
        public int isDeleted { get; set; } = 0;

	}
}
