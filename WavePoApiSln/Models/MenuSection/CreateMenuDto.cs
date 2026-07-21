namespace WavePoApiSln.Models.MenuSection
{
    public class CreateMenuDto
    {
       
        public string MenuName { get; set; }
        public int ParentId { get; set; } = 0;
        public string? Url { get; set; } = string.Empty;
        public string? Icon { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int OrderNo { get; set; } = 0;
    }
}
