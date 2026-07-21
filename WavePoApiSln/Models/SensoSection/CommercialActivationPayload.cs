using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;

namespace WavePoApiSln.Models.SensoSection
{
    public class CommercialActivationPayload
    {
        public string action { get; set; }
        public List<CcoEntity> ccoEntity { get; set; }
        public List<MkycEntity> mkycEntity { get; set; }
    }

    public class CcoEntity
    {
        public string customerId { get; set; } = "SENSE1007";
        public string? utrNo { get; set; } = "00000";
        public string? invoiceNo { get; set; } = "000000";
        public string iccid { get; set; }
        public string? projectName { get; set; } = "AIS140_AS-IN-DL-000004";
        public string? productName { get; set; } = "QoSim UICC PLUG INDL DUAL Bootstrap 4G FGD BS_1 CS_12 (A,B) 300MB_200S";
        public string? requestDate { get; set; } = DateTime.Now.ToString("ddMMyy");
        public string? price { get; set; } = "00";
    }

    public class MkycEntity
    {
        public string iccid { get; set; }
        public string imei { get; set; }= "111111111111111";
        public string deviceSerialNo { get; set; } = "1111111111111111111";
        public string? deviceModel { get; set; } = "VTS";
        public string? deviceMake { get; set; } = "ABCD";

        public string? engineNo { get; set; } = "Applied For";
        public string? chassisNo { get; set; } = "Applied For";
        public string? vehicleRegNo { get; set; } = "Applied For";

        public string? ownerName { get; set; } = "Ashish";
        public string? ownerMobile { get; set; } = "8953275221";
        public string? ownerAddress { get; set; } = "Complete Address of custodian";

        public string? proofOfIdentityTypeStr { get; set; } = "Aadhar";
        public string? poiDocNo { get; set; } = "674013598954";
        public string? proofOfAddressTypeStr { get; set; } = "Aadhar";
        public string? poaDocNo { get; set; } = "674013598954";
    }



}
