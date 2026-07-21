using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class sim_integrator_master
    {
        [Key]
        public int integrator_code { get; set; }
        public string? integrator_name { get; set; }
    }
}
