using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class master_branch
    {
        [Key]
        public int pk_branch_id { get; set; }
        public string branch_name { get; set; }
        public string short_name { get; set; }
        public int created_by { get; set; }
        public DateTime created_date { get; set; }
        public int update_by { get; set; }
        public DateTime update_date { get; set; }
        public bool deleted { get; set; } = false;

    }
}
