using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class senso_request_child_ccoEntity
    {
        [Key]
        public long pk_request_cooEntity_id { get; set; }
        public string customerId { get; set; }
        public string? utrNo { get; set; }
        public string? invoiceNo { get; set; }
        public string? iccid { get; set; }
        public string? projectName { get; set; }
        public string? productName { get; set; }
        public string? requestDate { get; set; }
        public string? price { get; set; }
        public long fk_parent_id { get; set; }
    }
}
