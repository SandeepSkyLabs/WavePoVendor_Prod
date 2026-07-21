using Newtonsoft.Json;

namespace WavePoApiSln.Models.SimActivationSection
{
    public class TaisysGetDetailsRequest
    {
        [JsonProperty("deviceIccid")]
        public List<string> DeviceIccid { get; set; }
    }


    public class TaisysGetActivationRequest
    {
        [JsonProperty("reqId")]
        public string reqId { get; set; }
    }
}
