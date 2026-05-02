using apipos.Application.Interfaces;
using apipos.Domain.Entities;
using apipos.Infrastructure.Persistence;

namespace apipos.Infrastructure.Services;

public class SupplierService : ISupplierService
{
    private readonly AppDbContext _db;

    public SupplierService(AppDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<Supplier> GetAll() => _db.Suppliers.ToList();

    public Supplier? GetById(int id) => _db.Suppliers.FirstOrDefault(s => s.Id == id);

    public Supplier Create(Supplier supplier)
    {
        _db.Suppliers.Add(supplier);
        _db.SaveChanges();
        return supplier;
    }

    public Supplier? Update(int id, Supplier supplier)
    {
        var existing = _db.Suppliers.FirstOrDefault(s => s.Id == id);
        if (existing is null)
        {
            return null;
        }

        existing.Name = supplier.Name;
        existing.ContactEmail = supplier.ContactEmail;
        _db.SaveChanges();
        return existing;
    }

    public bool Delete(int id)
    {
        var existing = _db.Suppliers.FirstOrDefault(s => s.Id == id);
        if (existing is null)
        {
            return false;
        }

        _db.Suppliers.Remove(existing);
        _db.SaveChanges();
        return true;
    }
}
