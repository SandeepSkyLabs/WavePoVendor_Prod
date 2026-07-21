namespace WavePoApiSln.Models.DeviceMakeMaster
{
    public class DeviceMakeMasterModel
    {
        public int pk_device_make_id { get; set; }
        public string device_make_name { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public bool is_deleted { get; set; }
    }
}
