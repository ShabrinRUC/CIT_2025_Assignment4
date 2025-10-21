using Assignment4.DataServiceLayer.Models;
using System.ComponentModel.DataAnnotations.Schema;


[Table("orderdetails")]
public class OrderDetails
{
    [Column("orderid")]
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    [Column("productid")]
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    [Column("unitprice")]
    public double UnitPrice { get; set; }

    [Column("quantity")]
    public short Quantity { get; set; }

    [Column("discount")]
    public double Discount { get; set; }

    public override string ToString() => $"{Product.Name} x{Quantity} @ {UnitPrice:C2}";

    public string ToString(string? format)
    {
        if (!string.IsNullOrEmpty(format))
            return UnitPrice.ToString(format);
        return ToString();
    }

    public string ToString(string? format, IFormatProvider? provider)
    {
        if (!string.IsNullOrEmpty(format))
            return UnitPrice.ToString(format, provider);
        return ToString();
    }
}
