using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.MenuMaster
{
    public class MenuMaster_Add
    {
        [Required]
        public string menu_name { get; set; }

        [Required]
        public string menu_icon { get; set; }
        public string menu_image_url { get; set; }

        [Required]
        public bool menu_status { get; set; }

        [Required]
        public int menu_display_order { get; set; }

        [Required]
        public string menu_path { get; set; }

        [Required]
        public string created_by { get; set; }
    }
}
