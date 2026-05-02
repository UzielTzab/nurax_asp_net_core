using Microsoft.AspNetCore.Mvc;
using apipos.Application.Interfaces;
using apipos.Domain.Entities;

namespace apipos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _suppliers;

    public SuppliersController(ISupplierService suppliers)
    {
        _suppliers = suppliers;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Supplier>> GetAll()
    {
        return Ok(_suppliers.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Supplier> GetById(int id)
    {
        var supplier = _suppliers.GetById(id);
        if (supplier is null)
        {
            return NotFound();
        }

        return Ok(supplier);
    }

    [HttpPost]
    public ActionResult<Supplier> Create([FromBody] Supplier newSupplier)
    {
        var created = _suppliers.Create(newSupplier);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Supplier> Update(int id, [FromBody] Supplier updatedSupplier)
    {
        var updated = _suppliers.Update(id, updatedSupplier);
        if (updated is null)
        {
            return NotFound();
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _suppliers.Delete(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}