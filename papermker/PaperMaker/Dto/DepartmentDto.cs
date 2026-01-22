using PaperMaker.models;

namespace PaperMaker.Dto
{
    public class DepartmentDto
    {
        public int Id { get; set; }  // Primary key
        public int BranchId { get; set; }  // Foreign key
        
        public string Name { get; set; }
        public List<ClassDto> Classes { get; set; }
    }
}
