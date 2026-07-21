using Newtonsoft.Json;

namespace WavePoApiSln.Models.SimActivationSection
{
    public class SimStatusItem
    {
        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("companyName")]
        public string CompanyName { get; set; }

        [JsonProperty("createdAt")]
        public DateTime? CreatedAt { get; set; } 

        [JsonProperty("statusUpdateTime")]
        public DateTime? StatusUpdateTime { get; set; } 

        [JsonProperty("type")]
        public string Type { get; set; }
    }
}
