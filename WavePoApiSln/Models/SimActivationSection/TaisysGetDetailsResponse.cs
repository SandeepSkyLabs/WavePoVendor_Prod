using Newtonsoft.Json;

namespace WavePoApiSln.Models.SimActivationSection
{
    public class TaisysGetDetailsResponse
    {
        [JsonProperty("apiResponseCode")]
        public string ApiResponseCode { get; set; }

        [JsonProperty("apiResponseMsg")]
        public string ApiResponseMsg { get; set; }

        [JsonProperty("imeiEntityCount")]
        public int? ImeiEntityCount { get; set; } = 0;

        [JsonProperty("imeiEntity")]
        public List<ImeiEntity> ImeiEntity { get; set; }
    }
}
