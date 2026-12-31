using ATS_Friendly_CV_Generator.Models;

namespace ATS_Friendly_CV_Generator.Services;

public record Run(string Text, bool Bold = false, string? Href = null);

public enum BlockKind { Paragraph, Bullet, EntryHeading }

/// <param name="Date">Right-aligned text, only used by <see cref="BlockKind.EntryHeading"/>.</param>
/// <param name="SpaceBefore">Extra space above the block, in points.</param>
public record Block(BlockKind Kind, List<Run> Runs, string? Date = null, double SpaceBefore = 0);

/// <param name="Groups">Blocks in the same group are kept on the same page.</param>
public record Section(string Title, List<List<Block>> Groups);

/// <summary>
/// The CV template: which sections appear, in what order, and how each line reads.
/// Both the on-screen preview and the PDF are drawn from this, so they always agree.
/// </summary>
public record CvLayout(string Name, string JobTitle, List<List<Run>> ContactLines, List<Section> Sections)
{
    private const string Separator = "  |  ";

    public static CvLayout From(CvDocument cv)
    {
        var info = cv.Info;
        var contactLines = new List<List<Run>>
        {
            Join(Plain(info.Location), Plain(info.Phone), Email(info.Email)),
            Join(Link(info.LinkedIn), Link(info.GitHub), Link(info.Website)),
        };

        var sections = new List<Section>
        {
            new("Profile", Paragraphs(info.Summary)),
            new("Key Skills", Skills(cv.Skills)),
            new("Work Experience", cv.Experience.SelectMany(e =>
                Entry(JoinText(", ", e.JobTitle, e.Company), e.DateRange, null, e.Description)).ToList()),
            new("Projects", cv.Projects.Select(Project).Where(g => g.Count > 0).ToList()),
            new("Education", cv.Education.SelectMany(e =>
                Entry(Clean(e.Qualification), e.DateRange, e.Institution, e.Summary)).ToList()),
            new("Certificates", Lines(cv.Certificates).Select(l => new List<Block> { Bullet(l) }).ToList()),
            new("Additional Information", Paragraphs(cv.AdditionalInfo)),
        };
        sections.RemoveAll(s => s.Groups.Count == 0);

        // The heading already leaves a gap, so the first block doesn't need its own.
        foreach (var first in sections.Select(s => s.Groups[0]))
            first[0] = first[0] with { SpaceBefore = 0 };

        return new CvLayout(Clean(info.FullName), Clean(info.JobTitle), contactLines.Where(l => l.Count > 0).ToList(), sections);
    }

    private static List<List<Block>> Paragraphs(string? text) =>
        Lines(text).Select(l => new List<Block> { new(BlockKind.Paragraph, [new Run(l.Replace(" | ", Separator))]) }).ToList();

    /// <summary>One line per category, even if the user added the same category more than once.</summary>
    private static List<List<Block>> Skills(List<SkillsItem> skills)
    {
        var lines = new List<(string Category, List<string> Skills)>();
        foreach (var item in skills)
        {
            var category = Clean(item.Category).TrimEnd(':', ' ');
            var list = Clean(item.Skills).Trim(',', ' ');
            if (category == "" && list == "") continue;

            var index = category == "" ? -1 : lines.FindIndex(l => l.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            if (index < 0)
            {
                index = lines.Count;
                lines.Add((category, []));
            }
            if (list != "") lines[index].Skills.Add(list);
        }

        var groups = new List<List<Block>>();
        foreach (var (category, parts) in lines)
        {
            var list = string.Join(", ", parts);
            var runs = new List<Run>();
            if (category != "") runs.Add(new Run(list == "" ? category : category + ": ", Bold: true));
            if (list != "") runs.Add(new Run(list));
            groups.Add([new Block(BlockKind.Paragraph, runs, SpaceBefore: 3)]);
        }
        return groups;
    }

    private static List<List<Block>> Entry(string heading, string? date, string? subheading, string? bullets)
    {
        var blocks = new List<Block>();
        if (heading != "" || Clean(date) != "")
            blocks.Add(new Block(BlockKind.EntryHeading, [new Run(heading, Bold: true)], Clean(date), SpaceBefore: 4));
        if (Clean(subheading) != "")
            blocks.Add(new Block(BlockKind.Paragraph, [new Run(Clean(subheading))], SpaceBefore: 2));

        var lines = Lines(bullets);
        if (lines.Count > 0) blocks.Add(Bullet(lines[0]) with { SpaceBefore = 2 });

        // Keep the heading with its first bullet; later bullets may flow on to the next page.
        var groups = new List<List<Block>>();
        if (blocks.Count > 0) groups.Add(blocks);
        groups.AddRange(lines.Skip(1).Select(l => new List<Block> { Bullet(l) }));
        return groups;
    }

    private static List<Block> Project(ProjectItem p)
    {
        var (name, tech, description) = (Clean(p.Name), Clean(p.Technologies), Clean(p.Description));
        var title = tech == "" ? name : $"{name} ({tech})".Trim();
        var runs = new List<Run>();
        if (title != "") runs.Add(new Run(description == "" ? title : title + ": ", Bold: true));
        if (description != "") runs.Add(new Run(description));

        var gap = " ";
        foreach (var (label, url) in new[] { ("Live", p.LiveUrl), ("Code", p.CodeUrl), ("Demo", p.DemoUrl) })
        {
            if (Link(url) is not { } link) continue;
            runs.Add(new Run((runs.Count == 0 ? "" : gap) + label + ": "));
            runs.Add(link);
            gap = "  ";
        }
        return runs.Count == 0 ? [] : [new Block(BlockKind.Bullet, runs)];
    }

    private static Block Bullet(string text) => new(BlockKind.Bullet, [new Run(text)]);

    private static List<Run> Join(params Run?[] runs)
    {
        var line = new List<Run>();
        foreach (var run in runs.OfType<Run>())
        {
            if (line.Count > 0) line.Add(new Run(Separator));
            line.Add(run);
        }
        return line;
    }

    private static Run? Plain(string? text) => Clean(text) is { Length: > 0 } t ? new Run(t) : null;

    private static Run? Email(string? text) => Clean(text) is { Length: > 0 } t ? new Run(t, Href: "mailto:" + t) : null;

    /// <summary>Shows "github.com/me" whether or not the user typed "https://".</summary>
    private static Run? Link(string? text)
    {
        var url = Clean(text);
        if (url == "") return null;
        var isAbsolute = url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                      || url.StartsWith("http://", StringComparison.OrdinalIgnoreCase);
        var display = isAbsolute ? url[(url.IndexOf("//") + 2)..] : url;
        return new Run(display.TrimEnd('/'), Href: isAbsolute ? url : "https://" + url);
    }

    private static string Clean(string? text) =>
        string.Join(' ', (text ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string JoinText(string separator, params string?[] parts) =>
        string.Join(separator, parts.Select(Clean).Where(p => p != ""));

    /// <summary>One item per non-empty line, without any bullet character pasted from elsewhere.</summary>
    private static List<string> Lines(string? text) =>
        (text ?? "").Split('\n').Select(StripBullet).Where(l => l != "").ToList();

    private static string StripBullet(string line)
    {
        line = Clean(line).TrimStart('•', '●', '▪').TrimStart();
        return line.StartsWith("- ") || line.StartsWith("* ") ? line[2..] : line;
    }
}
