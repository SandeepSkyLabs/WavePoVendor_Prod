namespace WavePoApiSln.Models.device
{
    public class device_delink_bulk_dto
    {
        public int? fk_customer_id { get; set; }
        public List<ImeiList> imeiList { get; set; }
    }

    public class ImeiList
    {
        public string imei_no { get; set; }
        public string? remarks { get; set; }
        public bool? d_status { get; set; } = false;

    }
}
