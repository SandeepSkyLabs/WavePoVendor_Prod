namespace WavePoApiSln.Models.device
{
    public class vahan_device_master_editDTO
    {
        public int device_id { get; set; }
        public string uid { get; set; }
        public string imei { get; set; }
        public string iccid { get; set; }

        public int? fk_device_make_id { get; set; } = 0;
        public int? fk_device_model_id { get; set; } = 0;

        public int? fk_sim_type_id { get; set; }
        public int? fk_vahan_backend_id { get; set; } = 0;
    }
}
