using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class VahanMenuMaster
    {
        [Key]
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public int ParentId { get; set; } = 0;
        public string? Url { get; set; }=string.Empty;
        public string? Icon { get; set; } = string.Empty;
        public bool IsActive { get; set; }=false;
        public DateTime CreatedDate { get; set; }=DateTime.Now;
        public int OrderNo { get; set; } = 0;
        public bool? is_web { get; set; } = false;
    }
}
