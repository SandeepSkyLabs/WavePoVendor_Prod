using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class customer_plan_master
    {
        [Key]
        public int pk_plan_id { get; set; }
        public int fk_customer_id { get; set; }
        public int fk_customer_role_id { get; set; }
        public int fk_category_id { get; set; }
        public int fk_sub_category_id { get; set; }
        public decimal days { get; set; }
        public decimal extra_days { get; set; }
        public decimal plan_rate { get; set; }
        public DateTime created_on { get; set; } = DateTime.Now;
        public int created_by { get; set; } = 0;
        public DateTime updated_on { get; set; } = DateTime.Now;
        public int updated_by { get; set; } = 0;
        public DateTime deleted_on { get; set; } = DateTime.Now;
        public int deleted_by { get; set; } = 0;
        public bool is_deleted { get; set; } = false;
        public bool is_active { get; set; } = true;
        public DateTime plan_start_date { get; set; } = DateTime.Now;
        public DateTime plan_end_date { get; set; } = DateTime.Now;
        public int fk_device_category_id { get; set; }
        public int fk_device_subcategory_id { get; set; }
        public int fk_integrator_code { get; set; } = 0;
        public int? fk_backend_id { get; set; } = 0;
        public int? fk_sim_profile_id { get; set; } = 0;


        


    }
}
