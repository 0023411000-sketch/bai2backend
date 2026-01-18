using bt.Core.Entities;

namespace bt.Core.Interfaces;

public interface IClassRepository
{
    Task<IEnumerable<Class>> GetAllAsync();
    Task<Class?> GetByIdAsync(int id);
    Task AddAsync(Class entity);
}

public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task AddAsync(Student entity);
    Task UpdateAsync(Student entity);
    Task DeleteAsync(int id);
}
