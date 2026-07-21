namespace WavePoApiSln.Models.MenuSection
{
    public class GetMenuMasterListRequest
    {
        // search: matches MenuName or ParentMenuName
        public string? search { get; set; }

        // filter: "Parent" | "Child" | null (all)
        //public string? menuStatus { get; set; }

        // filter: true | false | null (all)
       // public bool? isActive { get; set; }

        // pagination
        public int page { get; set; } = 1;
        public int pageSize { get; set; } = 20;
    }
}
