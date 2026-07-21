using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class master_device_make_model
    {
        [Key]
        public int pk_device_model_id { get; set; }
        public int fk_device_make_id { get; set; }
        public string device_model_name { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.Now;
        public int UpdatedBy { get; set; }
        public bool is_deleted { get; set; } = false;
    }
}
