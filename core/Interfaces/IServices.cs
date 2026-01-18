using bt.Core.Entities;

namespace bt.Core.Interfaces;

public interface IClassService
{
    Task<IEnumerable<Class>> GetClassesAsync();
    Task<Class?> GetClassByIdAsync(int id);
    Task CreateClassAsync(Class entity);
}

public interface IStudentService
{
    Task<IEnumerable<Student>> GetStudentsAsync();
    Task<Student?> GetStudentByIdAsync(int id);
    Task AddStudentAsync(Student student);
    Task UpdateStudentAsync(int id, Student student);
    Task DeleteStudentAsync(int id);
}
