using System.Security.Principal;

namespace WavePoApiSln.Models.SensoSection
{
    public class CheckSimBulkResponse
    {
        public string apiResponseCode { get; set; }
        public string apiResponseMsg { get; set; }
        public int sim_entity_count { get; set; }
        public List<SimEntity> sim_entity { get; set; }
    }

    public class SimEntity
    {
        public string iccid { get; set; }
        public string cardState { get; set; }
        public string cardStatus { get; set; }
        public string activateOn { get; set; }
        public string expiredOn { get; set; }
        public double dataUsage { get; set; }
        public string dataUsageDate { get; set; }
        public string primaryTSP { get; set; }
        public string primaryMSISDN { get; set; }
        public string primaryStatus { get; set; }
        public string fallbackTSP { get; set; }
        public string fallbackMSISDN { get; set; }
        public string fallbackStatus { get; set; }
    }
}
