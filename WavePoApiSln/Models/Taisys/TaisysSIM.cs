using System.Globalization;

namespace WavePoApiSln.Models.Taisys
{
    public class TaisysSIM
    {
        private string? _activationOn;
        private string? _expiredOn;

        public string iccid { get; set; }
        public string cardState { get; set; }
        public string cardStatus { get; set; }

        public string? activateOn
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_activationOn))
                    return null;

                if (DateTime.TryParseExact(
                        _activationOn,
                        "dd-MM-yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime dt))
                {
                    return dt.ToString("yyyy-MM-dd");
                }

                return null;
            }
            set { _activationOn = value; }
        }

        public string? expiredOn
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_expiredOn))
                    return null;

                if (DateTime.TryParseExact(
                        _expiredOn,
                        "dd-MM-yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime dt))
                {
                    return dt.ToString("yyyy-MM-dd");
                }

                return null;
            }
            set { _expiredOn = value; }
        }

        public string dataUsage { get; set; }
        public string dataUsageDate { get; set; }
        public string primaryTSP { get; set; }
        public string primaryMSISDN { get; set; }
        public string primaryStatus { get; set; }
        public string fallbackTSP { get; set; }
        public string fallbackMSISDN { get; set; }
        public string fallbackStatus { get; set; }
    }
}
