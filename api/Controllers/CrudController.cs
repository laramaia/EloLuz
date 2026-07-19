using Microsoft.AspNetCore.Mvc;
using RedeLuz.Application.Interfaces;
using RedeLuz.Domain.Common;

namespace RedeLuz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CrudController<TEntity, TCreateDto> : ControllerBase 
    where TEntity : AuditedAggregateRoot
{
    protected readonly IService<TEntity> Service;

    protected CrudController(IService<TEntity> service)
    {
        Service = service;
    }

    [HttpPost]
    public virtual async Task<ActionResult<TEntity>> Create([FromBody] TEntity entity, CancellationToken cancellationToken)
    {
        await Service.AddAsync(entity);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = (entity as dynamic).Id }, entity);
    }

    [HttpGet("{id:guid}")]
    public virtual async Task<ActionResult<TEntity>> GetByIdAsync(Guid id)
    {
        var entity = await Service.GetByIdAsync(id);

        if (entity is null)
            return NotFound();

        return Ok(entity);
    }

    [HttpPut("{id:guid}")]
    public virtual async Task<IActionResult> Update(
    Guid id,
    [FromBody] TEntity entity)
    {
        if (id != entity.Id)
            return BadRequest();

        await Service.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete]
    public virtual async Task<IActionResult> Remove(Guid id)
    {
        await Service.RemoveAsync(id);
        return NoContent();
    }
}
