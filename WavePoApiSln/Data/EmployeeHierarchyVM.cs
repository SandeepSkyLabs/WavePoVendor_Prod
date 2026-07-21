namespace WavePoApiSln.Data
{
    public class EmployeeHierarchyVM
    {
        public int EmpId { get; set; }
        public int RoleId { get; set; }
        public string FirstName { get; set; }
        public string OrgName { get; set; }
        public int? ParentId { get; set; }
        public string RoleName { get; set; }
        public int Level { get; set; }
    }
}
