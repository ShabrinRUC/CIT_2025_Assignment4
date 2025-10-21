using Assignment4.DataServiceLayer.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment4.DataServiceLayer.Models
{


    [Table("products")]
    public class Product
    {
        [Key]
        [Column("productid")]
        public int Id { get; set; }

        [Column("productname")]
        public string Name { get; set; } = null!;

        [Column("unitprice")]
        public double UnitPrice { get; set; }

        [Column("quantityperunit")]
        public string? QuantityPerUnit { get; set; }

        [Column("unitsinstock")]
        public short UnitsInStock { get; set; }

        [Column("categoryid")]
        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        [NotMapped]
        public string CategoryName => Category != null ? Category.Name : string.Empty;

        public ICollection<OrderDetails> OrderDetails { get; set; } = new List<OrderDetails>();

        public override string ToString() => $"{Name} ({CategoryName})";

        public string ToString(string? format)
        {
            if (string.IsNullOrEmpty(format))
                return ToString();
            return UnitPrice.ToString(format);
        }
    }
}
