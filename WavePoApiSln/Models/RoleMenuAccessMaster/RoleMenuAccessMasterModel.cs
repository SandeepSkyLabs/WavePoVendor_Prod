namespace WavePoApiSln.Models.RoleMenuAccessMaster
{
    public class RoleMenuAccessMasterModel
    {
        public int pk_role_menu_id { get; set; }
        public int fk_role_id { get; set; }
        public int fk_menu_id { get; set; }
        public int fk_sub_menu_id { get; set; }
        public short view_access { get; set; }
        public short add_access { get; set; }
        public short edit_access { get; set; }
        public short delete_access { get; set; }
        public short no_access { get; set; }
        public short is_active { get; set; }
        public short is_deleted { get; set; }
        public int created_by { get; set; }
        public DateTime created_on { get; set; }
        public int updated_by { get; set; }
        public DateTime updated_on { get; set; }
    }
}
