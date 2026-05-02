using apipos.Domain.Entities;

namespace apipos.Application.Interfaces;

public interface ISupplierService
{
    IReadOnlyList<Supplier> GetAll();

    Supplier? GetById(int id);

    Supplier Create(Supplier supplier);

    Supplier? Update(int id, Supplier supplier);

    bool Delete(int id);
}
