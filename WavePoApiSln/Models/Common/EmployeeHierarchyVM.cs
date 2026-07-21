namespace WavePoApiSln.Models.Common
{
    public class EmployeeHierarchyVM
    {
        public int EmpId { get; set; }
        public string FirstName { get; set; }
        public int RoleId { get; set; }
        public int? ParentId { get; set; }
        public string RoleName { get; set; }
    }
}
