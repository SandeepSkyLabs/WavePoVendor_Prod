namespace WavePoApiSln.Models.SensoSection
{
    public class GetCcoStatusResponse
    {
        public string apiResponseCode { get; set; }
        public string apiResponseMsg { get; set; }
        public string srid { get; set; }
        public string requestedDate { get; set; }
        public string cardCount { get; set; }
        public string srStatus { get; set; }
        public string failReason { get; set; }
        public string actionRequested { get; set; }
        public string closureDate { get; set; }
    }
}
