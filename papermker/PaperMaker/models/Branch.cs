namespace PaperMaker.models
{
    public class Branch
    {

        public int Id { get; set; }  // Primary key
        public int OrganizationId { get; set; }  // Foreign key
        public Organization Organization { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public ICollection<Department> Departments { get; set; }
       
    }
}
