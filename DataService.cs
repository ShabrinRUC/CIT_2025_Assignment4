using Assignment4.DataServiceLayer;
using Assignment4.DataServiceLayer.Models;
using Assignment4.DataServiceLayer.Models.DTOs;
using Microsoft.EntityFrameworkCore;

public class DataService
{
    private readonly NorthwindContext _context;

    public DataService()
    {
        _context = new NorthwindContext();
    }

    public Order? GetOrder(int id)
    {
        return _context.Orders
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                    .ThenInclude(p => p.Category)
            .FirstOrDefault(o => o.Id == id);
    }

    public List<Order> GetOrdersByShipName(string shipName)
    {
        return _context.Orders
            .Where(o => o.ShipName != null && o.ShipName.Contains(shipName))
            .Select(o => new Order
            {
                Id = o.Id,
                Date = o.Date,
                Required = o.Required,
                ShipName = o.ShipName,
                ShipCity = o.ShipCity
            }).ToList();
    }

    public List<Order> GetOrders()
    {
        return _context.Orders
            .Select(o => new Order
            {
                Id = o.Id,
                Date = o.Date,
                Required = o.Required,
                ShipName = o.ShipName,
                ShipCity = o.ShipCity
            }).ToList();
    }

    public List<OrderDetails> GetOrderDetailsByOrderId(int orderId)
    {
        return _context.OrderDetails
            .Include(od => od.Product)
            .Where(od => od.OrderId == orderId)
            .ToList();
    }

    public List<OrderDetails> GetOrderDetailsByProductId(int productId)
    {
        return _context.OrderDetails
            .Include(od => od.Product)
            .Include(od => od.Order)
            .Where(od => od.ProductId == productId)
            .OrderBy(od => od.OrderId)
            .ToList();
    }

    public Product? GetProduct(int id)
    {
        return _context.Products
            .Include(p => p.Category)
            .FirstOrDefault(p => p.Id == id);
    }

    public List<ProductNameCategoryDto> GetProductByName(string substring)
    {
        substring = substring.ToLower();
        return _context.Products
            .Include(p => p.Category)
            .Where(p => p.Name.ToLower().Contains(substring))
            .Select(p => new ProductNameCategoryDto
            {
                ProductName = p.Name,
                CategoryName = p.Category.Name
            }).ToList();
    }

    public List<Product> GetProductByCategory(int categoryId)
    {
        return _context.Products
            .Include(p => p.Category)
            .Where(p => p.CategoryId == categoryId)
            .ToList();
    }

    public Category? GetCategory(int id)
    {
        return _context.Categories.FirstOrDefault(c => c.Id == id);
    }

    public List<Category> GetCategories()
    {
        return _context.Categories.ToList();
    }

    public Category CreateCategory(string name, string description)
    {
        var category = new Category { Name = name, Description = description };
        _context.Categories.Add(category);
        _context.SaveChanges();
        return category;
    }

    public bool UpdateCategory(int id, string name, string description)
    {
        var category = _context.Categories.FirstOrDefault(c => c.Id == id);
        if (category == null) return false;

        category.Name = name;
        category.Description = description;
        _context.SaveChanges();
        return true;
    }

    public bool DeleteCategory(int id)
    {
        var category = _context.Categories.FirstOrDefault(c => c.Id == id);
        if (category == null) return false;

        _context.Categories.Remove(category);
        _context.SaveChanges();
        return true;
    }
}