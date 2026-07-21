using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WavePoApiSln.Data
{
    public class taisys_bulk_request_master
    {
        [Key]
        public long pk_taisys_request_id { get; set; }
        public string taisys_request_no { get; set; }
        public int fk_plan_category_id { get; set; }
        public int fk_plan_sub_category_id { get; set; }
        public decimal validity { get; set; }
        public string action_name { get; set; }
        public int created_by { get; set; }
        public DateTime created_date { get; set; } = DateTime.Now;
        public int updated_by { get; set; }
        public DateTime updated_date { get; set; } = DateTime.Now;
        public bool deleted { get; set; }
        public int fk_device_category_id { get; set; }
        public int fk_device_subcategory_id { get; set; }
        public int fk_sim_type_id { get; set; }
        public int fk_backend_id { get; set; }
        public decimal plan_rate { get; set; }
        public decimal total_amount { get; set; }
        public int sim_count { get; set; }
        public int fk_sim_profile_id { get; set; }
    }
}
