using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class sim_activation_master
    {
        [Key]
        public Guid request_id { get; set; }
        public long? fk_user_id { get; set; }      
        public DateTime? request_date { get; set; }
        public int? plan_cat_id { get; set; }
        public int? plan_sub_cat_id { get; set; }
        public decimal? days { get; set; }
        public decimal? months { get; set; }
        public bool request_status { get; set; } = false;
        public int? no_of_sim { get; set; }
        public decimal? request_rate { get; set; }
        public decimal? request_amount { get; set; }
        public decimal? cgst { get; set; }
        public decimal? sgst { get; set; }
        public decimal? igst { get; set; }
        public decimal? cgst_amt { get; set; }
        public decimal? sgst_amt { get; set; }
        public decimal? igst_amt { get; set; }
        public decimal? total_tax { get; set; }
        public decimal? net_amount { get; set; }


       
        public string? taisys_status_c { get; set; }
        public string? taisys_message_c { get; set; }
        public string? taisys_resultObj_c { get; set; }
        public string? taisys_status_r { get; set; }
        public string? taisys_message_r { get; set; }
        public string? taisys_resultObj_r_reason { get; set; }
        public string? taisys_resultObj_r_status { get; set; }
        public string? taisys_resultObj_r_requestId { get; set; }
        public string? taisys_resultObj_r_company_name { get; set; }
        public DateTime? taisys_resultObj_r_createdAt { get; set; }
        public DateTime? taisys_resultObj_r_status_update_time { get; set; }
        public string? taisys_resultObj_r_type { get; set; }

        public string? int_request_status { get; set; } = "PENDING";

        public string? request_no { get; set; }


        public int? fk_device_category_id { get; set; } = 0;
        public int? fk_device_subcategory_id { get; set; } = 0;
        public int? fk_integrator_code { get; set; } = 0;
        public int? fk_backend_id { get; set; } = 0;
        public int? fk_sim_profile_id { get; set; } = 0;


    }
}
