using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.subMenuMaster
{
    public class SubMenuMaster_Edit
    {
        [Required]
        public int pk_submenu_id { get; set; }
        [Required]
        public int fk_menu_id { get; set; }
        [Required]
        public string menu_name { get; set; }
        [Required]
        public string menu_icon { get; set; }
        public string? menu_image_url { get; set; }

        [Required]
        public bool menu_status { get; set; }

        [Required]
        public int menu_display_order { get; set; }

        [Required]
        public string menu_path { get; set; }

        [Required]
        public int updated_by { get; set; }
    }
}
