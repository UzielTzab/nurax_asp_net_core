using apipos.Domain.Entities;

namespace apipos.Application.Interfaces;

public interface IProductService
{
    IReadOnlyList<Product> GetAll();

    Product? GetById(int id);

    Product Create(Product product);

    Product? Update(int id, Product product);

    bool Delete(int id);
}
