using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_role_menu_maping
    {
        [Key]
        public int pk_role_menu_map_id { get; set; }
        public int? fk_role_id { get; set; }
        public int? fk_menu_id { get; set; }
        public int created_by {  get; set; }
        public DateTime? created_date  { get; set; }
        //public RoleMaster RoleMaster { get; set; }
        //public VahanMenuMaster VahanMenuMaster { get; set; }
    }
}
