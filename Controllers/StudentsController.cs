using Microsoft.AspNetCore.Mvc;
using bt.Core.Entities;
using bt.Core.Interfaces;

namespace bt.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;
    public StudentsController(IStudentService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetStudentsAsync());

    [HttpPost]
    public async Task<IActionResult> Create(Student student)
    {
        await _service.AddStudentAsync(student);
        return Ok(student);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var res = await _service.GetStudentByIdAsync(id);
        return res != null ? Ok(res) : NotFound();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Student student)
    {
        if (id != student.Id) return BadRequest();
        await _service.UpdateStudentAsync(id, student);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteStudentAsync(id);
        return NoContent();
    }
}