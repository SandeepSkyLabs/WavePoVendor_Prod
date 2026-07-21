namespace WavePoApiSln.Models.MenuSection
{
    public class MenuAccessVM
    {
        public int? ParentId { get; set; }

        public string? ParentMenu { get; set; }

        public int MenuId { get; set; }

        public string? ChildMenu { get; set; }

        public bool? IsWeb { get; set; }

        public string? MenuFor { get; set; }

        public int? RoleMenuMapId { get; set; }

        public int? RoleId { get; set; }

        public string? LinkStatus { get; set; }

        public bool? IsActive { get; set; }

        public string? RoleName { get; set; }
    }
}
