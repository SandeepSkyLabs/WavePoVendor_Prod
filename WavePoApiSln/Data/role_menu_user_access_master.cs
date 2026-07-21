using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class role_menu_user_access_master
    {
        [Key]
        public int pk_user_menu_id { get; set; }
        public int fk_role_id { get; set; }
        public int fk_menu_id { get; set; }
        public int fk_user_id { get; set; }
        public bool view_access { get; set; }=false;
        public bool add_access { get; set; } = false;
        public bool edit_access { get; set; } = false;
        public bool delete_access { get; set; } = false;
        public bool no_access { get; set; } = false;
        public bool is_active { get; set; }=true;
        public bool is_deleted { get; set; }=false;
        public int? created_by { get; set; } = 0;
        public DateTime? created_on { get; set; }=DateTime.Now;
        public int? updated_by { get; set; }=0;
        public DateTime? updated_on { get; set; }=DateTime.Now;
        public bool? is_web { get; set; } = false;
    }
}
