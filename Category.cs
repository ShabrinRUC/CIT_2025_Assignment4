using Assignment4.DataServiceLayer.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment4.DataServiceLayer.Models
{


    [Table("categories")]
    public class Category
    {
        [Key]
        [Column("categoryid")]
        public int Id { get; set; }

        [Column("categoryname")]
        public string Name { get; set; } = null!;

        [Column("description")]
        public string? Description { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();

        public override string ToString() => $"{Name}";

        // Added overload for test suite
        public string ToString(string? format)
        {
            if (string.IsNullOrEmpty(format))
                return ToString();
            return Id.ToString(format);
        }

        // Added overload with IFormatProvider
        public string ToString(string? format, IFormatProvider? provider)
        {
            if (string.IsNullOrEmpty(format))
                return ToString();
            return Id.ToString(format, provider);
        }
    }
}