using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class senso_request_child_mkycEntity
    {
        [Key]
        public long pk_request_mkycEntity_id { get; set; }
        public string mkyc_iccid { get; set; }
        public string imei { get; set; }
        public string deviceSerialNo { get; set; }
        public string? deviceModel { get; set; }
        public string? deviceMake { get; set; }
        public string? engineNo { get; set; }
        public string? chassisNo { get; set; }
        public string? vehicleRegNo { get; set; }
        public string? ownerName { get; set; }
        public string? ownerMobile { get; set; }
        public string? ownerAddress { get; set; }
        public string? proofOfIdentityTypeStr { get; set; }
        public string? poiDocNo { get; set; }
        public string? proofOfAddressTypeStr { get; set; }
        public string? poaDocNo { get; set; }
        public DateTime posted_date { get; set; } = DateTime.Now;
        public int posted_by { get; set; } = 0;
        public string? sim_status { get; set; } = "PENDING";
        public long fk_parent_id { get; set; }
    }
}
