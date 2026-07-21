using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_device_master
    {
        [Key]
        public int device_id { get; set; }
        public string uid { get; set; }
        public string imei { get; set; }
        public string iccid { get; set; }
        public int fk_manufacture_id { get; set; }
        public int? fk_distributor_id { get; set; }
        public int? fk_dealer_id { get; set; }
        public int? fk_device_type_id { get; set; }

        
        public DateTime? created_date { get; set; }
        public DateTime? updated_date { get; set; }

        public bool is_active { get; set; } = true;
        public bool is_deleted { get; set; } = false;

        public string? ref_no { get; set; }


        public int? fk_device_make_id { get; set; } = 0;
        public int? fk_device_model_id { get; set; } = 0;

        public int? fk_sim_type_id { get; set; } = 0;
        public int? fk_vahan_backend_id { get; set; } = 0;

        public int? created_by { get; set; } = 0;
        public int? deleted_by { get; set; } = 0;
        public int? updated_by { get; set; } = 0;
        
    }
}
