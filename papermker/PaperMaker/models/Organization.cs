namespace PaperMaker.models
{
    public class Organization
    {
        public int Id { get; set; }  // Primary key
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactInfo { get; set; }
        public ICollection<Branch> Branches { get; set; }
        public int BranchCount => Branches?.Count ?? 0;
        public int DepartmentCount => Branches?.Sum(b => b.Departments?.Count ?? 0) ?? 0;
        public int ClassCount => Branches?.Sum(b => b.Departments?.Sum(d => d.Classes?.Count ?? 0) ?? 0) ?? 0;
        public int SubjectCount => Branches?.Sum(b => b.Departments?.Sum(d => d.Classes?.Sum(c => c.Subjects?.Count ?? 0) ?? 0) ?? 0) ?? 0;
        public int UnitCount => Branches?.Sum(b => b.Departments?.Sum(d => d.Classes?.Sum(c => c.Subjects?.Sum(s => s.Units?.Count ?? 0) ?? 0) ?? 0) ?? 0) ?? 0;
        public int QuestionCount => Branches?.Sum(b => b.Departments?.Sum(d => d.Classes?.Sum(c => c.Subjects?.Sum(s => s.Units?.Sum(u => u.Questions?.Count ?? 0) ?? 0) ?? 0) ?? 0) ?? 0) ?? 0;
    }



}
