namespace linq.Domain.Entities
{
    public class Subject
    { 
        public int SubjectId { set; get; }
        public string? SubjectName { set; get; }

        public ICollection<Mark> Marks { get; set; } = new List<Mark>();
    }
}
