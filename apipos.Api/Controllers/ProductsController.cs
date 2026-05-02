using Microsoft.AspNetCore.Mvc;
using apipos.Application.Interfaces;
using apipos.Domain.Entities;

namespace apipos.Api.Controllers;

// [ApiController] activa comportamiento de API: validacion automatica del modelo
// y respuestas 400 cuando el body es invalido.
[ApiController]
// [Route] define la ruta base del controlador. [controller] se reemplaza por "products".
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;

    public ProductsController(IProductService products)
    {
        _products = products;
    }

    // [HttpGet] asocia este metodo a solicitudes HTTP GET para la ruta base.
    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll()
    {
        return Ok(_products.GetAll());
    }

    // [HttpGet] con plantilla de ruta permite GET por id: /api/products/5.
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = _products.GetById(id);
        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    public ActionResult<Product> Create(
        // [FromBody] indica que el parametro se llena desde el body JSON.
        [FromBody] Product newProduct)
    {
        var created = _products.Create(newProduct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Product> Update(
        int id,
        // [FromBody] indica que el parametro se llena desde el body JSON.
        [FromBody] Product updatedProduct)
    {
        var updated = _products.Update(id, updatedProduct);
        if (updated is null)
        {
            return NotFound();
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _products.Delete(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
