using Microsoft.EntityFrameworkCore;
using bt.Core.Entities;
using bt.Core.Interfaces;
using bt.Infrastructure.Data;

namespace bt.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;
    public StudentRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Student>> GetAllAsync() => await _context.Students.ToListAsync();
    public async Task<Student?> GetByIdAsync(int id) => await _context.Students.FindAsync(id);
    public async Task AddAsync(Student entity)
    {
        _context.Students.Add(entity);
        await _context.SaveChangesAsync();
    }
    public async Task UpdateAsync(Student entity)
    {
        _context.Students.Update(entity);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var st = await _context.Students.FindAsync(id);
        if (st != null) {
            _context.Students.Remove(st);
            await _context.SaveChangesAsync();
        }
    }
}
