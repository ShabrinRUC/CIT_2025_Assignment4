using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment4.DataServiceLayer.Models
{


    [Table("orders")]
    public class Order
    {
        [Key]
        [Column("orderid")]
        public int Id { get; set; }

        // We need to make non-nullable so Date.ToString("format") works (maybe)
        [Column("orderdate")]
        public DateTime Date { get; set; }

        [Column("requireddate")]
        public DateTime Required { get; set; }

        [Column("shipname")]
        public string? ShipName { get; set; }

        [Column("shipcity")]
        public string? ShipCity { get; set; }

        public ICollection<OrderDetails>? OrderDetails { get; set; } = new List<OrderDetails>();

        public override string ToString() => $"Order {Id} ({ShipName})";

        // Optional format overload
        public string ToString(string? format)
        {
            if (string.IsNullOrEmpty(format))
                return ToString();
            return Date.ToString(format);
        }
    }
}
