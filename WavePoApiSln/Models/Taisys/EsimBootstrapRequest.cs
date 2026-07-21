using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.Taisys
{
    public class EsimBootstrapRequest
    {
        [Required(ErrorMessage = "Action Required")]
        public string Action { get; set; } = "";
        [Required(ErrorMessage = "Iccid Required")]
        public string Iccid { get; set; } = "";
        public string PO_Number { get; set; } = "";
        public string DeviceImei { get; set; } = "";
        public string DeviceEsn { get; set; } = "";
        public string DeviceMake { get; set; } = "";
        public string DeviceModel { get; set; } = "";
        public string EngineNumber { get; set; } = "";
        public string RegistrationNumber { get; set; } = "";
        public string SingleDualStatus { get; set; } = "";
        [Required(ErrorMessage = "PlanName Required")]
        public string PlanName { get; set; } = "";
        [Required(ErrorMessage = "Validity Required")]
        public string Validity { get; set; } = "";
        public string Project { get; set; } = "";
        public string RTO_State { get; set; } = "";
       
        public string Device_type { get; set; } = "VTS";
        public string CustodianName { get; set; } = "";
        public string CustodianMobNumber { get; set; } = "";
        public string PoiType { get; set; } = "";
        public string PoiNumber { get; set; } = "";
        public string PoaType { get; set; } = "";
        public string PoaNumber { get; set; } = "";
        public string AddressProofPath { get; set; } = "";
        public string IDProofS3Path { get; set; } = "";
        public string Pan_S3_Path { get; set; } = "";
        public string Address { get; set; } = "";
        public string City { get; set; } = "";
        public string Pincode { get; set; } = "";
        [Required(ErrorMessage = "IP1 Required")]
        public string IP1 { get; set; } = "";
        public string IP2 { get; set; } = "";
        public string IP3 { get; set; } = "";
        public string IP4 { get; set; } = "";
        [Required(ErrorMessage = "Mob_1 Required")]
        public string Mob_1 { get; set; } = "";
        public string Mob_2 { get; set; } = "";
        public string Mob_3 { get; set; } = "";
        public string Mob_4 { get; set; } = "";
        [Required(ErrorMessage = "Profile Required")]
        public string Profile { get; set; } = "A+B";
    }

}
