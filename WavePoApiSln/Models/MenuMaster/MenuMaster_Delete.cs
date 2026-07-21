using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.MenuMaster
{
    public class MenuMaster_Delete
    {
        [Required]
        public int MenuId { get; set; }
    }
}
