using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace FinalDataLayerLibrary.Models
{
    [Table("FinalOrder")]
    public class FinalOrder //Модель заказов
    {
        [Key]
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string ClientName { get; set; }
        public int PickupCode { get; set; }
        public string OrderStatus { get; set; }
    }
}
