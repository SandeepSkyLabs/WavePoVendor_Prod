using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.SensoSection
{
    public class sim_api_log
    {
        [Key]
        public long log_id { get; set; }
        public string iccid { get; set; }
        public DateTime request_time { get; set; }
        public DateTime? response_time { get; set; }
        public bool is_success { get; set; }
        public int? http_status_code { get; set; }
        public string response_json { get; set; }
        public string error_message { get; set; }
    }
}
