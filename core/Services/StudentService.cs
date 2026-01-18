using bt.Core.Entities;
using bt.Core.Interfaces;

namespace bt.Core.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;
    public StudentService(IStudentRepository repo) => _repo = repo;

    public async Task<IEnumerable<Student>> GetStudentsAsync() => await _repo.GetAllAsync();
    public async Task<Student?> GetStudentByIdAsync(int id) => await _repo.GetByIdAsync(id);
    public async Task AddStudentAsync(Student student) => await _repo.AddAsync(student);
    
    public async Task UpdateStudentAsync(int id, Student student)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing != null)
        {
            existing.FullName = student.FullName;
            existing.Email = student.Email;
            existing.DateOfBirth = student.DateOfBirth;
            existing.ClassId = student.ClassId;
            await _repo.UpdateAsync(existing);
        }
    }
    public async Task DeleteStudentAsync(int id) => await _repo.DeleteAsync(id);
}
