using Microsoft.AspNetCore.Mvc;

namespace WavePoApiSln.Models.Taisys
{
    public class EsimCustomerUploadRequest
    {
        [FromForm(Name = "action")]
        public string action { get; set; }

        [FromForm(Name = "Iccid")]
        public string Iccid { get; set; }

        [FromForm(Name = "PO_Number")]
        public string PO_Number { get; set; }

        [FromForm(Name = "deviceImei")]
        public string deviceImei { get; set; }

        [FromForm(Name = "deviceEsn")]
        public string deviceEsn { get; set; }

        [FromForm(Name = "deviceMake")]
        public string deviceMake { get; set; }

        [FromForm(Name = "deviceModel")]
        public string deviceModel { get; set; }

        [FromForm(Name = "engineNumber")]
        public string engineNumber { get; set; }

        [FromForm(Name = "registrationNumber")]
        public string registrationNumber { get; set; }

        [FromForm(Name = "Single/Dual_status")]
        public string Single_Dual_status { get; set; }

        [FromForm(Name = "PlanName")]
        public string PlanName { get; set; }

        [FromForm(Name = "Validity")]
        public string Validity { get; set; }

        [FromForm(Name = "Project")]
        public string Project { get; set; }

        [FromForm(Name = "RTO_State")]
        public string RTO_State { get; set; }

        [FromForm(Name = "Device_type")]
        public string Device_type { get; set; }

        [FromForm(Name = "custodianName")]
        public string custodianName { get; set; }

        [FromForm(Name = "custodianMobNumber")]
        public string custodianMobNumber { get; set; }

        [FromForm(Name = "poiType")]
        public string poiType { get; set; }

        [FromForm(Name = "poiNumber")]
        public string poiNumber { get; set; }

        [FromForm(Name = "poaType")]
        public string poaType { get; set; }

        [FromForm(Name = "poaNumber")]
        public string poaNumber { get; set; }

        [FromForm(Name = "AddressProofPath")]
        public string AddressProofPath { get; set; }

        [FromForm(Name = "IDProofS3Path")]
        public string IDProofS3Path { get; set; }

        [FromForm(Name = "pan_S3_path")]
        public string pan_S3_path { get; set; }

        [FromForm(Name = "Address")]
        public string Address { get; set; }

        [FromForm(Name = "City")]
        public string City { get; set; }

        [FromForm(Name = "Pincode")]
        public string Pincode { get; set; }

        [FromForm(Name = "IP1")]
        public string IP1 { get; set; }

        [FromForm(Name = "IP2")]
        public string IP2 { get; set; }

        [FromForm(Name = "IP3")]
        public string IP3 { get; set; }

        [FromForm(Name = "IP4")]
        public string IP4 { get; set; }

        [FromForm(Name = "Mob_1")]
        public string Mob_1 { get; set; }

        [FromForm(Name = "Mob_2")]
        public string Mob_2 { get; set; }

        [FromForm(Name = "Mob_3")]
        public string Mob_3 { get; set; }

        [FromForm(Name = "Mob_4")]
        public string Mob_4 { get; set; }

        [FromForm(Name = "Profile")]
        public string Profile { get; set; }
    }
}
