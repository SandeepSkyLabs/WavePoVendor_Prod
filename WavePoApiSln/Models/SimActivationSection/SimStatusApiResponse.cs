using Newtonsoft.Json;

namespace WavePoApiSln.Models.SimActivationSection
{
    public class SimStatusApiResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("resultObj")]
        public List<SimStatusItem> ResultObj { get; set; }
    }
}
