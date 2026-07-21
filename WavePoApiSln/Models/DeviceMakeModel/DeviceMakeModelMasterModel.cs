namespace WavePoApiSln.Models.DeviceMakeModel
{
    public class DeviceMakeModelMasterModel
    {
        public int pk_device_model_id { get; set; }
        public int fk_device_make_id { get; set; }
        public string device_model_name { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool is_deleted { get; set; }
    }
}
