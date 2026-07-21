using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class senso_access_key_token_master
    {
        [Key]
        public int pk_sens_code { get; set; }
        public int fk_user_id { get; set; }
        public string relationId { get; set; }
        public string shared_key { get; set; }
        public string access_key { get; set; }
        public string access_token { get; set; }
        public string environment { get; set; }
        
        public DateTime generation_date { get; set; } = DateTime.Now;
    }
}
