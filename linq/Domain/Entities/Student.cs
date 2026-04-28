namespace linq.Domain.Entities
{
    public class Student
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentEmail {  get; set; }


        public ICollection<Mark> Marks { get; set; } = new List<Mark>();
    }
}
