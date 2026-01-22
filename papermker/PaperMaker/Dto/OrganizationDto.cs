using PaperMaker.models;

namespace PaperMaker.Dto;

public class OrganizationDto
{

    public int Id { get; set; }  // Primary key
    public string Name { get; set; }
    public string Address { get; set; }
    public string ContactInfo { get; set; }
    public List<BranchDto> Branches { get; set; }
    public int BranchCount { get; set; }
    public int DepartmentCount { get; set; }
    public int ClassCount { get; set; }
    public int SubjectCount { get; set; }
    public int UnitCount { get; set; }
    public int QuestionCount { get; set; }

}
