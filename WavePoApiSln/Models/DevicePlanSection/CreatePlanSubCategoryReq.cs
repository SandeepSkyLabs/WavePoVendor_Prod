namespace WavePoApiSln.Models.DevicePlanSection
{
    public class CreatePlanSubCategoryReq
    {
      
        public int fk_category_id { get; set; }
        public string sub_category_name { get; set; }

        public decimal? validityInDays { get; set; } = 0;

    }
}
