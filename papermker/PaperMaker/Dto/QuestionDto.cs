using PaperMaker.models;

namespace PaperMaker.Dto
{
    public class QuestionDto
    {
        public int Id { get; set; }  // Primary key
        public int UnitId { get; set; }  // Foreign key
        public string Name { get; set; }
        public string Text { get; set; }
        public QuestionType Type { get; set; }
        public DifficultyLevel Difficulty { get; set; }
    }
}
