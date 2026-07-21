namespace WavePoApiSln.Models.InventorySection
{
    public class DeviceInventoryViewModel
    {
        public int total_device { get; set; } = 0;
        public int alloted_device { get; set; } = 0;
        public int unalloted_device { get; set; } = 0;
        public int expired_device { get; set; } = 0;
        public List<DeviceViewModel> deviceViewModel { get; set; }
    }

    public class DeviceViewModel
    {
        public int device_id { get; set; }
        public string uid { get; set; }
        public string imei { get; set; }
        public string iccid { get; set; }

        public int? fk_device_type_id { get; set; }

        public string vahan_sno { get; set; }
        public string vahan_string { get; set; }
        public string integrator_name { get; set; }
        public string? first_sim { get; set; }
        public string? first_tsp { get; set; }

        public string? second_sim { get; set; }
        public string? second_tsp { get; set; }
        public string? card_state { get; set; }
        public string? card_status { get; set; }
        public DateTime? alloted_date { get; set; }
        public DateTime? activated_date { get; set; }
        public DateTime? valid_till_date { get; set; }
        public string? sim_duration { get; set; }
        public int? fk_manufacture_id { get; set; }
        public int? fk_distributor_id { get; set; }
        public int? fk_dealer_id { get; set; }
        public string? manufacture_name { get; set; }
        public string? distributor_name { get; set; }
        public string? dealer_name { get; set; }
        public int? integrator_code { get; set; }
        public string? ticket_id { get; set; }
        public string? ticket_status { get; set; }
        public string? ticket_action { get; set; }
        public int? in_days { get; set; }
        public int? plan_category_id { get; set; } = 0;
        public string? plan_category_name { get; set; } = "No Service";
        public string action_name { get; set; } = "";
        public string filter_key_name { get; set; } = "";
        public string? device_make { get; set; } = "";
        public string? device_model { get; set; } = "";
        public decimal? r_validity { get; set; } = 0;
        public string? BackendName { get; set; } = "";
        public int? fk_vahan_backend_id { get; set; } = 0;

        public int? fk_sim_profile_id { get; set; } = 0;
        public string? fk_sim_profile_name { get; set; } = "" ;

        public int? fk_device_category_id { get; set; } = 0;
        public int? fk_device_subcategory_id { get; set; } = 0;

        public int? owner_id { get; set; } = 0;
        public string? owner_name { get; set; } = "";


    }
}
