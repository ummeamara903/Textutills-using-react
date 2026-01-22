namespace PaperMaker.models
{
    public class Question
    {
        public int Id { get; set; }  // Primary key
        public int UnitId { get; set; }
        
        public Unit Unit { get; set; }
        public string Name { get; set; }
        public string Text { get; set; }
        public QuestionType Type { get; set; }
        public DifficultyLevel Difficulty { get; set; }
    }
}
