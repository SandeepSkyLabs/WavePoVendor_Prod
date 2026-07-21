namespace WavePoApiSln.Models.InventorySection
{
    public class UploadBulkDataViewModel
    {
        public int device_id { get; set; }
        public string uid { get; set; }
        public string imei { get; set; }
        public string iccid { get; set; }

        public string manufacture_name { get; set; }
        public string? distributor_name { get; set; }
        public string? dealer_name { get; set; }
        public string? device_type_name { get; set; }
        public bool is_validate { get; set; } = false;
        public string? validation { get; set; }
        public string? device_make_name { get; set; } 
        public string? device_model_name { get; set; } 

    }
}
