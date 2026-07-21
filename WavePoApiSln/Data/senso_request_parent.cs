using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class senso_request_parent
    {
        [Key]
        public long pk_parent_request_id { get; set; }
        public string customerId { get; set; }
        public DateTime posted_date { get; set; }
        public int posted_by { get; set; }
        public string? apiResponseCode { get; set; }
        public string? apiResponseMsg { get; set; }
        public string? srId { get; set; }
        public string? reference { get; set; }

        // after sr status check fill this data
        public DateTime? requestedDate { get; set; }
        public int? cardCount { get; set; } = 0;
        public string? srStatus { get; set; }
        public string? failReason { get; set; }
        public string? actionRequested { get; set; }
        public DateTime? closureDate { get; set; }

    }
}
