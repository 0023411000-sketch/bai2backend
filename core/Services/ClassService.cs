using bt.Core.Entities;
using bt.Core.Interfaces;

namespace bt.Core.Services;

public class ClassService : IClassService
{
    private readonly IClassRepository _repo;
    public ClassService(IClassRepository repo) => _repo = repo;

    public async Task<IEnumerable<Class>> GetClassesAsync() => await _repo.GetAllAsync();
    public async Task<Class?> GetClassByIdAsync(int id) => await _repo.GetByIdAsync(id);
    public async Task CreateClassAsync(Class entity) => await _repo.AddAsync(entity);
}
