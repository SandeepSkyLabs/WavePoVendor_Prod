using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_taisys_default_ip_mobile
    {
        [Key]
        public int sr_no { get; set; }
        public string IP1 { get; set; }
        public string IP2 { get; set; }
        public string IP3 { get; set; }
        public string IP4 { get; set; }
        public string Mob_1 { get; set; }
        public string Mob_2 { get; set; }
        public string? Mob_3 { get; set; }
        public string? Mob_4 { get; set; }
        public DateTime last_updated { get; set; } = DateTime.Now;

        public long fk_user_id { get; set; }
    }
}
