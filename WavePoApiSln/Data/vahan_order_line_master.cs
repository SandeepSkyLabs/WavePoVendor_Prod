using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_order_line_master
    {
        [Key]
        public long id { get; set; }
        public long fk_order_header_id { get; set; }
        public int order_for { get; set; }
        public long fk_device_id { get; set; }
        public DateTime creation_time { get; set; }
        public DateTime last_update_on { get; set; }

        public long fk_request_id { get; set; }

        public int Issued_by { get; set; }

        public int? fk_device_type_id { get; set; } = 0;

        public int fk_manufacturer_id { get; set; } = 0;
        public int fk_distributor_id { get; set; } = 0;
        public int fk_dealer_id { get; set; } = 0;
        public string issue_type { get; set; }

    }
}
