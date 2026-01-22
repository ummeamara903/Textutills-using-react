using PaperMaker.models;

namespace PaperMaker.Dto
{
    public class SubjectDto
    {
        public int Id { get; set; }  // Primary key
        public int ClassId { get; set; }  // Foreign key
        public string Name { get; set; }
        public List<UnitDto> Units { get; set; }
    }
}
