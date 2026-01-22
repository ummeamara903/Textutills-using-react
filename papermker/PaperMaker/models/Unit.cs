namespace PaperMaker.models
{
    public class Unit
    {
        public int Id { get; set; }  // Primary key
        public int SubjectId { get; set; }  // Foreign key
        public Subject Subject { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public ICollection<Question> Questions { get; set; } 
    }
}
