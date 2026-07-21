namespace WavePoApiSln.Models.CustomerPlanSection
{
    public class UpdateCustomerPlanReq
    {
        public int pk_plan_id { get; set; }
        public int fk_customer_id { get; set; }
        public int fk_category_id { get; set; }
        public int fk_sub_category_id { get; set; }
        public int fk_device_category_id { get; set; }
        public int fk_device_subcategory_id { get; set; }
        public decimal days { get; set; }
        public decimal extra_days { get; set; }
        public decimal plan_rate { get; set; }
        public DateTime plan_start_date { get; set; } = DateTime.Now;
        public DateTime plan_end_date { get; set; } = DateTime.Now;

        public int fk_integrator_code { get; set; }
        public int? fk_backend_id { get; set; } = 0;
        public int? fk_sim_profile_id { get; set; } = 0;
    }
}
