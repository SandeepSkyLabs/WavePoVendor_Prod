using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class sub_menu_master
    {
        [Key]
        public int pk_submenu_id { get; set; }
        public int fk_menu_id { get; set; }
        public string? menu_name { get; set; }
        public string? menu_icon { get; set; }
        public string? menu_image_url { get; set; }
        public bool menu_status { get; set; }
        public int menu_display_order { get; set; }
        public string? menu_path { get; set; }
        public int parent_id { get; set; }
        public bool is_deleted { get; set; }
        public int created_by { get; set; }
        public DateTime created_date { get; set; }
        public int? updated_by { get; set; }
        public DateTime? updated_date { get; set; }
    }
}
