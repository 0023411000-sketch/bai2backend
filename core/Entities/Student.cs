namespace bt.Core.Entities;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    
    public int ClassId { get; set; } // FK
    public Class? Class { get; set; } // Navigation property (Đã thêm ? để cho phép null)
}