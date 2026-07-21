using Newtonsoft.Json;

namespace WavePoApiSln.Models.SimActivationSection
{
    public class ImeiEntity
    {
        [JsonProperty("vehicleNumber")]
        public string VehicleNumber { get; set; }

        [JsonProperty("imei")]
        public string Imei { get; set; }

        [JsonProperty("operator1")]
        public string Operator1 { get; set; }

        [JsonProperty("operator2")]
        public string Operator2 { get; set; }

        [JsonProperty("cardState")]
        public string CardState { get; set; }

        [JsonProperty("cardStatus")]
        public string CardStatus { get; set; }

        [JsonProperty("activateOn")]
        public string? ActivateOn { get; set; }

        [JsonProperty("expiredOn")]
        public string? ExpiredOn { get; set; }

        [JsonProperty("dataUsage")]
        public string DataUsage { get; set; }

        [JsonProperty("dataUsageDate")]
        public DateTime? DataUsageDate { get; set; }

        [JsonProperty("primaryTSP")]
        public string PrimaryTSP { get; set; }

        [JsonProperty("primaryMSISDN")]
        public string PrimaryMSISDN { get; set; }

        [JsonProperty("primaryStatus")]
        public string PrimaryStatus { get; set; }

        [JsonProperty("fallbackTSP")]
        public string FallbackTSP { get; set; }

        [JsonProperty("fallbackMSISDN")]
        public string FallbackMSISDN { get; set; }

        [JsonProperty("fallbackStatus")]
        public string FallbackStatus { get; set; }

        [JsonProperty("iccid")]
        public string Iccid { get; set; }

        [JsonProperty("plan")]
        public string Plan { get; set; }

        [JsonProperty("singleDualStatus")]
        public string SingleDualStatus { get; set; }

        [JsonProperty("fallBackIccid")]
        public string FallBackIccid { get; set; }

        [JsonProperty("ip1")]
        public string Ip1 { get; set; }

        [JsonProperty("ip2")]
        public string Ip2 { get; set; }

        [JsonProperty("ip3")]
        public string Ip3 { get; set; }

        [JsonProperty("ip4")]
        public string Ip4 { get; set; }

        [JsonProperty("number1")]
        public string Number1 { get; set; }

        [JsonProperty("number2")]
        public string Number2 { get; set; }

        [JsonProperty("number3")]
        public string Number3 { get; set; }

        [JsonProperty("number4")]
        public string Number4 { get; set; }
    }
}
