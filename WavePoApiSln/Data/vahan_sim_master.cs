using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_sim_master
    {
        [Key]
        public long sim_id { get; set; }
        public int? fk_product_id { get; set; }
        public string iccid { get; set; }
        public string? first_imsi { get; set; }
        public string? first_sim { get; set; }
        public string? first_tsp { get; set; }
        public string? first_status { get; set; }
        public string? second_imsi { get; set; }
        public string? second_sim { get; set; }
        public string? second_tsp { get; set; }
        public string? second_status { get; set; }
        public string? card_state { get; set; }
        public string? card_status { get; set; }
        public DateTime?  alloted_date { get; set; }
        public DateTime? activated_date { get; set; }
        public DateTime? valid_till_date { get; set; }
        public DateTime? created_date { get; set; }
        public DateTime? last_updated_date { get; set; }
        public int? fk_integrator_code { get; set; }
        public string? ticket_id { get; set; }
        public string? ticket_status { get; set; }
        public string? ticket_action { get; set; }
        public bool is_updated { get; set; } = false;
        public string? filter_key { get; set; } = "";
        public int? in_days { get; set; } = 0;
        public string? sim_plan { get; set; } = "";
        public string? singleDualStatus { get; set; } = "";
        public string? fallBackIccid { get; set; } = "";
        public string? apiResponseCode { get; set; } = "";
        public string? apiResponseMsg { get; set; } = "";
        public decimal? ticket_validity { get; set; } = 0;
        public int? fk_vahan_backend_id { get; set; } = 0;
        public Guid? fk_request_no { get; set; }= Guid.Empty;
    }
}
