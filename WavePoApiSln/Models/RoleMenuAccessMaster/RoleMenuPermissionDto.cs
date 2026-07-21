namespace WavePoApiSln.Models.RoleMenuAccessMaster
{
    public class RoleMenuPermissionListDto
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;

        public int? SubMenuId { get; set; }
        public string? SubMenuName { get; set; }

        public bool IsSelected { get; set; }

        public bool ViewAccess { get; set; } = false;
        public bool AddAccess { get; set; } = false;
        public bool EditAccess { get; set; } = false;
        public bool DeleteAccess { get; set; } = false;
    }

    public class RolePermissionSaveDto
    {
        public int RoleId { get; set; }
        public int userId { get; set; }
        public int MenuId { get; set; }
        // 🔥 Nullable for direct menu permission
        public int? SubMenuId { get; set; }
        public int ViewAccess { get; set; }=0;
        public int AddAccess { get; set; } = 0;
        public int EditAccess { get; set; } = 0;
        public int DeleteAccess { get; set; } = 0;
        public bool IsWeb { get; set; } = true;
    }

    public class RolePermissionDeleteDto
    {
        public int RoleId { get; set; }
        public int userId { get; set; }
        public int MenuId { get; set; }

       
    }
}
