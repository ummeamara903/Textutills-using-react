namespace PaperMaker.models
{
    public class Subject
    {
        public int Id { get; set; }  // Primary key
        public int ClassId { get; set; }  // Foreign key
        public Class Class { get; set; }
        public string Name { get; set; }
        public ICollection<Unit> Units { get; set; }
    }
}
