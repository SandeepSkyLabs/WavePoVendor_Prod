using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class master_plan_category
    {
        [Key]
        public int pk_category_id { get; set; }
        public string category_name { get; set; }
        public DateTime created_on { get; set; } = DateTime.Now;
        public int created_by { get; set; } = 0;
        public DateTime updated_on { get; set; } = DateTime.Now;
        public int updated_by { get; set; } = 0;
        public DateTime deleted_on { get; set; } = DateTime.Now;
        public int deleted_by { get; set; } = 0;
        public bool is_deleted { get; set; } = false;
        public bool is_active { get; set; } = true;

        public string action_name { get; set; }

        public bool is_check { get; set; } = false;

        
    }
}
