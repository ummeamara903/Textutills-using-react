using PaperMaker.models;

namespace PaperMaker.Dto
{
    public class ClassDto
    {
    
            public int Id { get; set; }  // Primary key
            public int DepartmentId { get; set; }  // Foreign key
            public string Name { get; set; }
            public int Year { get; set; }
        public List<SubjectDto> Subjects { get; set; }
    }
}
