namespace WavePoApiSln.Models.DeviceSection
{
    public class DeviceDeleteReq
    {
        public int device_id { get; set; }
        public int? fk_manufacture_id { get; set; }
        public int? fk_distributor_id { get; set; }
        public int? fk_dealer_id { get; set; }
        public int? fk_customer_id { get; set; }=0;
        public bool? is_validate { get; set; } = false;
    }



}
