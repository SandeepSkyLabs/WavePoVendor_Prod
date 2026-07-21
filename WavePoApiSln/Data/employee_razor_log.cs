using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class employee_razor_log
    {
        [Key]
        public long razor_log_id { get; set; }
        public int pk_user_id { get; set; }
        public string user_razor_code { get; set; }
        public int log_by { get; set; }
        public DateTime log_date { get; set; }
        public bool razor_pay_status { get; set; } = true;
    }
}
