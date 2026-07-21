namespace WavePoApiSln.Models.Request
{
    public class SubCategoryPlanViewModel
    {
        public decimal? days { get; set; }
        public decimal plan_rate { get; set; }
        public decimal amount { get; set; }

        public decimal cgst { get; set; }
        public decimal sgst { get; set; }

        public decimal cgst_amt { get; set; }
        public decimal sgst_amt { get; set; }

        public decimal total_tax { get; set; }
        public decimal net_amount { get; set; }

        public decimal? validity { get; set; }
    }
}
