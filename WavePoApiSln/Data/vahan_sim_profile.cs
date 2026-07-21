using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class vahan_sim_profile
    {
        [Key]
        public int pk_sim_profile_id { get; set; }
        public string first_tsp { get; set; }
        public string second_tsp { get; set; }
        public string sim_plan { get; set; }
        public string fk_manufacturer_id { get; set; }
        public DateTime last_update_date { get; set; } = DateTime.Now;
        public int last_updated_by { get; set; }

        public string sim_profile { get; set; }
        
    }
}
