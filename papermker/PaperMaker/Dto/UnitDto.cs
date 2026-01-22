using PaperMaker.models;

namespace PaperMaker.Dto
{
    public class UnitDto
    {
        public int Id { get; set; }  // Primary key
        public int SubjectId { get; set; }  // Foreign key
  
        public string Name { get; set; }
        public string Description { get; set; }
        public List<QuestionDto> Questions { get; set; }

    }

}
