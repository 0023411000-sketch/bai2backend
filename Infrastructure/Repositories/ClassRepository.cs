using Microsoft.EntityFrameworkCore;
using bt.Core.Entities;
using bt.Core.Interfaces;
using bt.Infrastructure.Data;

namespace bt.Infrastructure.Repositories;

public class ClassRepository : IClassRepository
{
    private readonly AppDbContext _context;
    public ClassRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Class>> GetAllAsync() => await _context.Classes.ToListAsync();
    public async Task<Class?> GetByIdAsync(int id) => await _context.Classes.FindAsync(id);
    public async Task AddAsync(Class entity)
    {
        _context.Classes.Add(entity);
        await _context.SaveChangesAsync();
    }
}
