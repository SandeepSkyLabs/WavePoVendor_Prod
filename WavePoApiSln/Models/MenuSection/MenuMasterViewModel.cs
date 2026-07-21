namespace WavePoApiSln.Models.MenuSection
{
    public class MenuMasterViewModel
    {
        public int menuId { get; set; }
        public string menuName { get; set; }
        public int parentId { get; set; }
        public string url { get; set; }
        public string icon { get; set; }
        public bool isActive { get; set; }
        public DateTime createdDate { get; set; }
        public List<MenuMasterViewModel> subNav { get; set; } = new();
    }
}
