namespace WavePoApiSln.Models.TaisysBulkSection
{
    public class TaisysBulkRequest
    {

        public int fk_plan_category_id { get; set; }
        public int fk_plan_sub_category_id { get; set; }
        public int fk_device_category_id { get; set; }
        public int fk_device_subcategory_id { get; set; }
        public int fk_sim_type_id { get; set; } = 0;
        public int fk_backend_id { get; set; } = 0;
        public int fk_sim_profile_id { get; set; } = 0;  
        public decimal validity { get; set; } = 0;
        public string action_name { get; set; }
        public int created_by { get; set; }

        public int? owner_id { get; set; } = 0;
        public List<TaisysBulkChildRequest> child_request { get; set; }

    }

    public class TaisysBulkChildRequest
    {
        public string request_iccid { get; set; }
    }
}