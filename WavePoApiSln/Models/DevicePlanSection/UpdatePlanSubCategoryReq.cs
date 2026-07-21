namespace WavePoApiSln.Models.DevicePlanSection
{
    public class UpdatePlanSubCategoryReq
    {
        public int pk_sub_category_id { get; set; }
        public int fk_category_id { get; set; }
        public string sub_category_name { get; set; }

        public decimal? validityInDays { get; set; } = 0;

    }
}
