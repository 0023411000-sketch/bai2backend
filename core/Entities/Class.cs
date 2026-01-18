namespace bt.Core.Entities;

public class Class
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    // Quan hệ: Một lớp có nhiều sinh viên
    public ICollection<Student> Students { get; set; } = new List<Student>();
}