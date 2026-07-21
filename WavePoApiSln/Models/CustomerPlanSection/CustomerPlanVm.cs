namespace WavePoApiSln.Models.CustomerPlanSection
{
    public class CustomerPlanVm
    {
        public int pk_plan_id { get; set; }
        public int? fk_customer_id { get; set; }
        public int? fk_customer_role_id { get; set; }
        public int? fk_category_id { get; set; }
        public int? fk_sub_category_id { get; set; }

        public decimal? days { get; set; }
        public decimal? extra_days { get; set; }
        public decimal? plan_rate { get; set; }

        public DateTime? plan_start_date { get; set; }
        public DateTime? plan_end_date { get; set; }

        public int? fk_device_category_id { get; set; }
        public int? fk_device_subcategory_id { get; set; }

        public string? FirstName { get; set; }
        public string? RoleName { get; set; }

        public string? category_name { get; set; }
        public string? sub_category_name { get; set; }

        public string? device_category_name { get; set; }
        public string? device_subcategory_name { get; set; }

        public int? fk_integrator_code { get; set; }
        public string? integrator_name { get; set; }

        public decimal? validityInDays { get; set; } = 0;

        public bool? is_validate { get; set; }=false;

        public bool is_check { get; set; } = false;


        public int? fk_backend_id { get; set; } = 0;
        public int? fk_sim_profile_id { get; set; } = 0;
       
        public string? backend_name { get; set; }
        public string? sim_profile_name { get; set; }


    }
}
