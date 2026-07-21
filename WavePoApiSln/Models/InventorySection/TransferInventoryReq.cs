namespace WavePoApiSln.Models.InventorySection
{
    public class TransferInventoryReq
    {
        public int device_id { get; set; }
        public string uid { get; set; }
        public string imei { get; set; }
        public string iccid { get; set; }
        public int? fk_manufacture_id { get; set; }
        public int? fk_distributor_id { get; set; }
        public int? fk_dealer_id { get; set; }
    }

}
