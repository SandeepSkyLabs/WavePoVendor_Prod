using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class customer_otp
    {
        [Key]
        public int customer_id { get; set; }
        public string mobile_no { get; set; }
        public string email_id { get; set; }
        public int send_otp { get; set; }
        public DateTime created_on { get; set; }
    }
}
