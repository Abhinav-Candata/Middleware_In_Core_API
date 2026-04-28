namespace linq.Domain.Entities
{
    public class Mark
    {
        public int StudentId {  get; set; }
        public int SubjectId {  get; set; }
        public int MarkId { get; set; }
        public int Marks { get; set; }

        public Student Student { get; set; } = null!;
        public Subject Subject { get; set; } = null!;
    }
}
