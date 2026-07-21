using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class taisys_bulk_request_child
    {
        [Key]
        public long pk_upload_sim_id { get; set; }
        public long fk_taisys_request_id { get; set; }
        public string request_iccid { get; set; }
    }
}
