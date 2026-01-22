using PaperMaker.models;

namespace PaperMaker.Dto
{
    public class BranchDto
    {
        public int Id { get; set; }  // Primary key
        public int OrganizationId { get; set; }  // Foreign key
      
        public string Name { get; set; }
        public string Location { get; set; }

        public List<DepartmentDto> Departments { get; set; }

    }
}
