using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_activation_request_status
    {
        [Key]
        public long id { get; set; }
        public long fk_ar_id { get; set; }
        public int fk_status { get; set; }
        public string? comment { get; set; }
        public DateTime creation_time { get; set; }
        public DateTime last_update_time { get; set; }
    }
}
