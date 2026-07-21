namespace WavePoApiSln.Models.ReportSection
{
    public class VahanDataReportDTO
    {// vahan_device_master
        public int DeviceId { get; set; }
        public string? Uid { get; set; }
        public string? Imei { get; set; }
        public string? Iccid { get; set; }

        // vahan_device_upload
        public string? VahanSno { get; set; }
        public string? VahanString { get; set; }
        public DateTime? CreationDate { get; set; }
    }
}
