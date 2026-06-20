using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalDataLayerLibrary.Models
{
    [Table("FinalOrderItem")]
    public class FinalOrderItem //Вспомогательная таблица сущностей OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public string SKU { get; set; }
        public int Quantity { get; set; }
    }
}
