using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class maste_plan_sub_category
    {
        [Key]
        public int pk_sub_category_id { get; set; }
        public int fk_category_id { get; set; }
        public string sub_category_name { get; set; }
        public int days { get; set; } = 0;
        public int extra_days { get; set; } = 0;
        public decimal plan_rate { get; set; } = 0;
        public DateTime created_on { get; set; } = DateTime.Now;
        public int created_by { get; set; }=0;
        public DateTime updated_on { get; set; } = DateTime.Now;
        public int updated_by { get; set; } = 0;
        public DateTime deleted_on { get; set; } = DateTime.Now;
        public int deleted_by { get; set; } = 0;
        public bool is_deleted { get; set; } = false;
        public bool is_active { get; set; } = true;

        public decimal? validityInDays { get; set; } = 0;
    }
}
