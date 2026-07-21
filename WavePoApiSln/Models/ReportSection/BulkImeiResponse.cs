namespace WavePoApiSln.Models.ReportSection
{
    public class BulkImeiResponse
    {
        public int DeviceId { get; set; }

        public string UID { get; set; }

        public string IMEI { get; set; }

        public string ICCID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string VahanSno { get; set; }

        public string VahanString { get; set; }


        public bool Status { get; set; }

        public string Remarks { get; set; }
    }
}
