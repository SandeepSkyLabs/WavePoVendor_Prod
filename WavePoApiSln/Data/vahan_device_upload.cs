using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_device_upload
    {
        [Key]
        public long pk_upload_id { get; set; }
        public int fk_device_id { get; set; }
        public string vahan_sno { get; set; }
        public string vahan_string { get; set; }
        public DateTime creation_date { get; set; }
        public DateTime updated_date { get; set; }
    }
}
