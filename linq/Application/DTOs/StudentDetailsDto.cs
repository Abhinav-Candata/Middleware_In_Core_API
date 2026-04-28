public class StudentDetailsDto
{
    public string? StudentName { get; set; }
    public string? StudentEmail { get; set; }

    public List<SubjectMarkDto> Subjects { get; set; } = new();
}