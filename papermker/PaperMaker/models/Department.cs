using System.Security.Claims;

namespace PaperMaker.models
{
    public class Department
    {
        public int Id { get; set; }  // Primary key
        public int BranchId { get; set; }  // Foreign key
        public Branch Branch { get; set; }
        public string Name { get; set; }
        public ICollection<Class> Classes { get; set; } 
    }
}
