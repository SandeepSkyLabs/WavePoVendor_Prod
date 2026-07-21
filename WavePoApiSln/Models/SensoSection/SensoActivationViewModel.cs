namespace WavePoApiSln.Models.SensoSection
{
    public class SensoActivationViewModel
    {
        public long pk_parent_request_id { get; set; }
        public string customerId { get; set; }
        public DateTime posted_date { get; set; }
        public int posted_by { get; set; }
        public string? apiResponseCode { get; set; }
        public string? apiResponseMsg { get; set; }
        public string? srId { get; set; }
        public string? reference { get; set; }

        // after sr status check fill this data
        public DateTime? requestedDate { get; set; }
        public int? cardCount { get; set; } = 0;
        public string? srStatus { get; set; }
        public string? failReason { get; set; }
        public string? actionRequested { get; set; }
        public DateTime? closureDate { get; set; }

        public List<ccoEntity> ccoEntities { get; set; }
        public List<mkycEntity> mkycEntities { get; set; }

    }

    public class ccoEntity
    {
        public long pk_request_cooEntity_id { get; set; }
        public string customerId { get; set; }
        public string? utrNo { get; set; }
        public string? invoiceNo { get; set; }
        public string? iccid { get; set; }
        public string? projectName { get; set; }
        public string? productName { get; set; }
        public string? requestDate { get; set; }
        public string? price { get; set; }
        public long fk_parent_id { get; set; }

    }

    public class mkycEntity
    {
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
        public string sim_status { get; set; } = "PENDING";
        public long fk_parent_id { get; set; }

    }
}
