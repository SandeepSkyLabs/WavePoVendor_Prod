namespace WavePoApiSln.Models.MenuSection
{
    public class MenuViewModel
    {
        public int id { get; set; }
        public string name { get; set; }
        public string path { get; set; }
        public string iconPath { get; set; }
        public long fk_role_id { get; set; }
        public bool view_access { get; set; }
        public bool add_access { get; set; }
        public bool edit_access { get; set; }
        public bool delete_access { get; set; }
        public int ParentId { get; set; }
        public List<MenuViewModel> subNav { get; set; }

    }
}
