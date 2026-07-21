using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_customer_device_master
    {
        [Key]
        public long pk_assigned_id { get; set; }
        public long fk_device_id { get; set; }
        public long fk_assigned_to_user_id { get; set; }
        public long fk_assigned_by_user_id { get; set; }
        public DateTime assigned_datetime { get; set; }=DateTime.Now;
        public long created_by { get; set; } = 0;
        public DateTime created_date { get; set; } = DateTime.Now;
        public long? deleted_by { get; set; } = 0;
        public DateTime? deleted_date { get; set; }
        public bool? is_active { get; set; } = true;
    }
}
