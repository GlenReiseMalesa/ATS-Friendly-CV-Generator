using ATS_Friendly_CV_Generator.Models;

namespace ATS_Friendly_CV_Generator.Services;

/// <summary>A made-up CV that shows how each field is meant to be used.</summary>
public static class SampleCv
{
    public static CvDocument Create() => new()
    {
        Info = new()
        {
            FullName = "Thandi Example",
            JobTitle = "Junior Software Developer",
            Location = "Johannesburg, Gauteng",
            Phone = "000 000 0000",
            Email = "thandi@example.com",
            LinkedIn = "linkedin.com/in/thandi-example",
            GitHub = "github.com/thandi-example",
            Summary = "Junior software developer with a BSc in Information Technology. Builds web and mobile apps, from requirements through to deployment and maintenance.",
        },
        Skills =
        [
            new() { Category = "Languages", Skills = "C#, Java, JavaScript, SQL, HTML5, CSS3" },
            new() { Category = "Frameworks", Skills = "ASP.NET Core, Blazor, React.js" },
            new() { Category = "Tools and practices", Skills = "Git/GitHub, Docker, REST APIs, unit testing, Agile/Scrum" },
        ],
        Experience =
        [
            new()
            {
                JobTitle = "Junior Developer", Company = "Example Company", DateRange = "July 2025 – Present",
                Description = "Design, build and maintain the company website.\nTurn the needs of non-technical staff into production-ready features.",
            },
            new()
            {
                JobTitle = "IT Intern", Company = "Example Company", DateRange = "January 2025 – June 2025",
                Description = "Monitored site performance and uptime, and resolved issues before they affected visitors.",
            },
        ],
        Projects =
        [
            new()
            {
                Name = "Budget Buddy", Technologies = "C#, Blazor, SQLite", Description = "Budget planner that runs in the browser.",
                LiveUrl = "budget-buddy.example.com", CodeUrl = "github.com/thandi-example/budget-buddy",
            },
        ],
        Education =
        [
            new()
            {
                Qualification = "BSc Information Technology", Institution = "Example University", DateRange = "November 2024",
                Summary = "Selected as a teaching assistant",
            },
        ],
        Certificates = "RESTful APIs with Node.js and Express (2022)",
        AdditionalInfo = "Languages: English, isiZulu  |  Nationality: South African",
    };
}
