using apipos.Application.Interfaces;
using apipos.Domain.Entities;
using apipos.Infrastructure.Persistence;

namespace apipos.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<Product> GetAll() => _db.Products.ToList();

    public Product? GetById(int id) => _db.Products.FirstOrDefault(p => p.Id == id);

    public Product Create(Product product)
    {
        _db.Products.Add(product);
        _db.SaveChanges();
        return product;
    }

    public Product? Update(int id, Product product)
    {
        var existing = _db.Products.FirstOrDefault(p => p.Id == id);
        if (existing is null)
        {
            return null;
        }

        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.Stock = product.Stock;
        _db.SaveChanges();
        return existing;
    }

    public bool Delete(int id)
    {
        var existing = _db.Products.FirstOrDefault(p => p.Id == id);
        if (existing is null)
        {
            return false;
        }

        _db.Products.Remove(existing);
        _db.SaveChanges();
        return true;
    }
}
