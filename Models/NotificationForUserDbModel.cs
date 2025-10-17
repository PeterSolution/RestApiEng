using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServerApi.Models
{
    public class NotificationForUserDbModel
    {
        public int iddata { get; set; }
        public int idchat { get; set; }
        public int idduser { get; set; }
        public bool isseen { get; set; }
    }
}
