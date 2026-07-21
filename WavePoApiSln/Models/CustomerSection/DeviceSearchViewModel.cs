namespace WavePoApiSln.Models.CustomerSection
{
    public class DeviceSearchViewModel
    {
        public int device_id { get; set; }
        public string? uid { get; set; }
        public string? imei { get; set; }
        public string? iccid { get; set; }

        public int? fk_manufacture_id { get; set; }
        public int? fk_distributor_id { get; set; }
        public int? fk_dealer_id { get; set; }

        public string? ManufactureName { get; set; }
        public string? DistributerName { get; set; }
        public string? DealerName { get; set; }

        public string? device_subcategory_name { get; set; }

        public DateTime? activated_date { get; set; }
        public DateTime? alloted_date { get; set; }
        public string? card_state { get; set; }
        public string? card_status { get; set; }

        public string? first_imsi { get; set; }
        public string? first_sim { get; set; }
        public string? first_status { get; set; }
        public string? first_tsp { get; set; }

        public int? fk_integrator_code { get; set; }

        public DateTime? valid_till_date { get; set; }

        public string? integrator_name { get; set; }

        public int expired_in_days { get; set; }
        public string? device_status { get; set; }
    }
}
