using Microsoft.AspNetCore.Mvc;
using bt.Core.Entities;
using bt.Core.Interfaces;

namespace bt.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClassesController : ControllerBase
{
    private readonly IClassService _service;
    public ClassesController(IClassService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetClassesAsync());

    [HttpPost]
    public async Task<IActionResult> Create(Class entity)
    {
        await _service.CreateClassAsync(entity);
        return Ok(entity);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetClassByIdAsync(id);
        return result != null ? Ok(result) : NotFound();
    }
}