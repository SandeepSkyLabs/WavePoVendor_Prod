using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_oem_fitment_certificate_details
    {
        [Key]
        public long id { get; set; }
        public long fk_ar_id { get; set; }
        public DateTime? calibration_date { get; set; }
        public DateTime? recalibration { get; set; }
        public int? panic_count { get; set; }
        public string? invoice_no { get; set; }
        public DateTime? invoice_date { get; set; }
        public string? device_image { get; set; }
        public string? vehicle_image { get; set; }
        public string? fitment_image { get; set; }
        public DateTime creation_time { get; set; }
        public DateTime last_update_time { get; set; }

        public DateTime? Installation_date { get; set; }
        public string? type_tac_no { get; set; }

    }
}
