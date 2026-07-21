using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_ar_certificate
    {
        [Key]
        public long id { get; set; }
        public long fk_ar_id { get; set; }
        public string? backend_certificate { get; set; }
        public string? vahan_certificate { get; set; }
        public DateTime creation_time { get; set; }
        public DateTime last_update_on { get; set; }
    }
}
