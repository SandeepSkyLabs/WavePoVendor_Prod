namespace WavePoApiSln.Models.SensoSection
{
    public class Senso_Activation_Req
    {
        public string customerId { get; set; }
        public string utrNo { get; set; }
        public string invoiceNo { get; set; }
        public string projectName { get; set; }
        public string productName { get; set; }
        public string requestDate { get; set; }
        public string price { get; set; }

        // SIM / Device Details
        public string iccid { get; set; }
        public string imei { get; set; }
        public string deviceSerialNo { get; set; }
        public string deviceModel { get; set; }
        public string deviceMake { get; set; }

        // Vehicle Details
        public string engineNo { get; set; }
        public string chassisNo { get; set; }
        public string vehicleRegNo { get; set; }

        // Owner Details
        public string ownerName { get; set; }
        public string ownerMobile { get; set; }
        public string ownerAddress { get; set; }

        // KYC Details
        public string proofOfIdentityTypeStr { get; set; }
        public string poiDocNo { get; set; }
        public string proofOfAddressTypeStr { get; set; }
        public string poaDocNo { get; set; }
    }
}
