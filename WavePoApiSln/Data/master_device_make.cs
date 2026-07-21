using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class master_device_make
    {
        [Key]
        public int pk_device_make_id { get; set; }
        public string device_make_name { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int UpdatedBy { get; set; }
        public bool is_deleted { get; set; }

    }
}
