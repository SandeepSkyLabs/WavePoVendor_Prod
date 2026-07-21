using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class master_sim_profile
    {
        [Key]
        public int pk_sim_profile_id { get; set; }
        public string sim_profile_name { get; set; }
        public string first_sim_profile { get; set; }
        public string second_sim_profile { get; set; }
        public string? third_sim_profile { get; set; }
        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; } = 0;
        public int? DeletedBy { get; set; } = 0;
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? DeletedDate { get; set; }
        public bool? Deleted { get; set; } = false;
    }
}
