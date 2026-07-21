namespace WavePoApiSln.Models.SensoSection
{
    public class SensoSimDetailEntity
    {
        public string iccid { get; set; }


        public string cardState { get; set; }


        public string cardStatus { get; set; }


        public string orderId { get; set; }


        public int provisionedProfiles { get; set; }


        public int activeProfiles { get; set; }


        public string dualProfileActivationDate { get; set; }


        public string bootstrapActivationDate { get; set; }

        public string bootstrapExpiryDate { get; set; }


        public string commercialActivationDate { get; set; }


        public string commercialExpiryDate { get; set; }


        public string primaryTSP { get; set; }


        public string primaryMSISDN { get; set; }


        public string primaryStatus { get; set; }


        public string fallbackTSP { get; set; }


        public string fallbackMSISDN { get; set; }


        public string fallbackStatus { get; set; }


        public decimal dataUsage { get; set; }


        public string dataUsageDate { get; set; }
    }
}
