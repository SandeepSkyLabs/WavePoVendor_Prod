using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.DeviceMakeMaster
{
    public class DeviceMakeMaster_Delete
    {
        [Required]
        public int pk_device_make_id { get; set; }
    }
}
