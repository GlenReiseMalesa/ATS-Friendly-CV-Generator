namespace ATS_Friendly_CV_Generator.Models;

/// <summary>Everything the user types in. Saved in the browser as JSON.</summary>
public class CvDocument
{
    public InfoItem Info { get; set; } = new();
    public List<SkillsItem> Skills { get; set; } = new();
    public List<ExperienceItem> Experience { get; set; } = new();
    public List<ProjectItem> Projects { get; set; } = new();
    public List<EducationItem> Education { get; set; } = new();

    /// <summary>One certificate per line.</summary>
    public string? Certificates { get; set; }

    /// <summary>Free text, e.g. languages and nationality.</summary>
    public string? AdditionalInfo { get; set; }
}

public class InfoItem
{
    public string? FullName { get; set; }
    public string? JobTitle { get; set; }
    public string? Summary { get; set; }
    public string? Location { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? LinkedIn { get; set; }
    public string? GitHub { get; set; }
    public string? Website { get; set; }
}

public class SkillsItem
{
    public string? Category { get; set; }
    public string? Skills { get; set; }
}

public class ExperienceItem
{
    public string? JobTitle { get; set; }
    public string? Company { get; set; }
    public string? DateRange { get; set; }

    /// <summary>One bullet point per line.</summary>
    public string? Description { get; set; }
}

public class ProjectItem
{
    public string? Name { get; set; }
    public string? Technologies { get; set; }
    public string? Description { get; set; }
    public string? LiveUrl { get; set; }
    public string? CodeUrl { get; set; }
    public string? DemoUrl { get; set; }
}

public class EducationItem
{
    public string? Qualification { get; set; }
    public string? Institution { get; set; }
    public string? DateRange { get; set; }

    /// <summary>One bullet point per line.</summary>
    public string? Summary { get; set; }
}
