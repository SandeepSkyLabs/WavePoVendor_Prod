using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WavePoApiSln.Data
{
    public class taisys_activation_request_parent
    {
        [Key]
        public long pk_parent_request_id { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime request_date { get; set; } = DateTime.Now;
        public int no_of_sim { get; set; } = 0;
        public long created_by { get; set; } = 0;

        [Column(TypeName = "datetime")]
        public DateTime created_date { get; set; } = DateTime.Now;
        public long? updated_by { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? updated_date { get; set; }
        public long? deleted_by { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? deleted_date { get; set; }
        public bool deleted { get; set; } = false;
        public long? fk_customer_id { get; set; } = 0;
        public string request_status { get; set; }
        public string request_no { get; set; }
    }
}
