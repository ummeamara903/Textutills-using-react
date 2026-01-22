namespace PaperMaker.models
{
    public class Class
    {
        public int Id { get; set; }  // Primary key
        public int DepartmentId { get; set; }  // Foreign key
        public Department Department { get; set; }
        public string Name { get; set; }
        public int Year { get; set; }
        public ICollection<Subject> Subjects { get; set; }
    }
}
