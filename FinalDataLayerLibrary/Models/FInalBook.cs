using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalDataLayerLibrary.Models
{
    [Table("FinalBook")]
    public class FinalBook // Модель книг
    {
        [Key]
        public string SKU { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal Price { get; set; }
        public string Author { get; set; }
        public string Manufacturer { get; set; }
        public string Category { get; set; }
        public int ActiveDiscount { get; set; }
        public int InStock { get; set; }
        public string ProductDescription { get; set; }
        public string Photo { get; set; }
    }
}
