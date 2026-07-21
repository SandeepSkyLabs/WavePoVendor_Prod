using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class SocketLog
    {
        [Key]
        public int Id { get; set; }
        public string Message { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
