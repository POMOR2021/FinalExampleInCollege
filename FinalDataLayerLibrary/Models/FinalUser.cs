using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalDataLayerLibrary.Models
{
    [Table("FinalUser")]
    public class FinalUser // Модель пользователей
    {
        public string Role { get; set; }
        [Key]
        public string FullName { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
    }
}
