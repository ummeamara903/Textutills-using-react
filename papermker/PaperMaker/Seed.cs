
using Microsoft.EntityFrameworkCore;
using PaperMaker.models;


namespace PaperMaker.MyDb
{
    public class Seed
    {
        public void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new DataContext(
                serviceProvider.GetRequiredService<DbContextOptions<DataContext>>()))
            {
                // Look for any data already in the database.
                if (context.Organizations.Any())
                {
                    return;   // DB has been seeded
                }

                var organizations = new List<Organization>
                {
                    new Organization
                    {
                        Name = "Organization 1",
                        Address = "123 Main St",
                        ContactInfo = "info@org1.com",
                        Branches = new List<Branch>
                        {
                            new Branch
                            {
                                Name = "Branch 1",
                                Location = "Location 1",
                                Departments = new List<Department>
                                {
                                    new Department
                                    {
                                        Name = "Department 1",
                                        Classes = new List<Class>
                                        {
                                            new Class
                                            {
                                                Name = "Class 1",
                                                Year = 2024,
                                                Subjects = new List<Subject>
                                                {
                                                    new Subject
                                                    {
                                                        Name = "Subject 1",
                                                        Units = new List<Unit>
                                                        {
                                                            new Unit
                                                            {
                                                                Name = "Unit 1",
                                                                Description = "Description 1",
                                                                Questions = new List<Question>
                                                                {
                                                                    new Question
                                                                    {
                                                                                       
                                                                       Name="Question 1",
                                                                        Text = "Question 1",
                                                                        Type = QuestionType.MultipleChoice,
                                                                        Difficulty = DifficultyLevel.Easy
                                                                    },
                                                                    new Question
                                                                    {
                                                                          Name="Question 2",
                                                                        Text = "Question 2",
                                                                        Type = QuestionType.TrueFalse,
                                                                        Difficulty = DifficultyLevel.Medium
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    },
                    new Organization
                    {
                        Name = "Organization 2",
                        Address = "456 Elm St",
                        ContactInfo = "info@org2.com",
                        Branches = new List<Branch>
                        {
                            new Branch
                            {
                                Name = "Branch 2",
                                Location = "Location 2",
                                Departments = new List<Department>
                                {
                                    new Department
                                    {
                                        Name = "Department 2",
                                        Classes = new List<Class>
                                        {
                                            new Class
                                            {
                                                Name = "Class 2",
                                                Year = 2024,
                                                Subjects = new List<Subject>
                                                {
                                                    new Subject
                                                    {
                                                        Name = "Subject 2",
                                                        Units = new List<Unit>
                                                        {
                                                            new Unit
                                                            {
                                                                Name = "Unit 2",
                                                                Description = "Description 2",
                                                                Questions = new List<Question>
                                                                {
                                                                    new Question
                                                                    {
                                                                        Name = "Question 3",
                                                                        Text = "Question 3",
                                                                        Type = QuestionType.ShortAnswer,
                                                                        Difficulty = DifficultyLevel.Hard
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                };

                context.Organizations.AddRange(organizations);
                context.SaveChanges();
            }
        }
    }
}
