namespace ATS_Friendly_CV_Generator.Services;

/// <summary>
/// Turns a <see cref="CvLayout"/> into a pdfmake document definition (https://pdfmake.github.io/docs/).
/// All sizes are in points. The preview's matching values are in wwwroot/css/cv.css.
/// </summary>
public static class CvPdf
{
    private const string Accent = "#1f3a5f";
    private const double PageWidth = 595.28, SideMargin = 54, TopMargin = 45.3;
    private const double BodySize = 10.5, BodyLine = 13.05, HeadingSize = 12, HeadingLine = 14, BulletSize = 13;

    public static object Definition(CvLayout cv)
    {
        var content = new List<object>();
        if (cv.Name != "") content.Add(Text(cv.Name, 22, 26, Accent, 0));
        if (cv.JobTitle != "") content.Add(Text(cv.JobTitle, HeadingSize, HeadingLine, "#000000", 1.4));
        for (var i = 0; i < cv.ContactLines.Count; i++)
            content.Add(new { text = Runs(cv.ContactLines[i]), margin = Above(i == 0 ? 3.5 : 1) });

        foreach (var section in cv.Sections)
        {
            // Unbreakable, so a heading is never left alone at the bottom of a page.
            var start = new List<object>
            {
                Text(section.Title, HeadingSize, HeadingLine, Accent, 9.4),
                new
                {
                    canvas = new[] { new { type = "line", x1 = 0, y1 = 0, x2 = PageWidth - 2 * SideMargin, y2 = 0, lineWidth = 0.75, lineColor = Accent } },
                    margin = new[] { 0, 1.05, 0, 5.2 },
                },
            };
            start.AddRange(section.Groups[0].Select(Draw));
            content.Add(new { stack = start, unbreakable = true });
            content.AddRange(section.Groups.Skip(1).Select(g => (object)new { stack = g.Select(Draw).ToList(), unbreakable = true }));
        }

        return new
        {
            pageSize = "A4",
            pageMargins = new[] { SideMargin, TopMargin, SideMargin, TopMargin },
            info = new { title = Title(cv), author = cv.Name },
            language = "en",
            defaultStyle = new { font = "LiberationSans", fontSize = BodySize, lineHeight = BodyLine / BodySize, lineHeightMode = "css" },
            content,
        };
    }

    /// <summary>For example "Glen_Malesa_CV_Junior_Software_Developer.pdf".</summary>
    public static string FileName(CvLayout cv, string extension)
    {
        var words = $"{cv.Name} CV {cv.JobTitle}".Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var name = string.Concat(string.Join('_', words).Where(c => char.IsLetterOrDigit(c) || c is '_' or '-'));
        return name + extension;
    }

    private static string Title(CvLayout cv) =>
        cv.JobTitle == "" ? $"{cv.Name} CV".Trim() : $"{cv.Name} CV - {cv.JobTitle}".Trim();

    private static object Draw(Block block) => block.Kind switch
    {
        BlockKind.EntryHeading => new
        {
            columns = new object[] { new { width = "*", text = Runs(block.Runs) }, new { width = "auto", text = block.Date } },
            columnGap = 12,
            margin = Above(block.SpaceBefore),
        },
        BlockKind.Bullet => new
        {
            columns = new object[] { new { width = 18, text = "•", fontSize = BulletSize, lineHeight = BodyLine / BulletSize }, new { width = "*", text = Runs(block.Runs) } },
            margin = Above(block.SpaceBefore),
        },
        _ => new { text = Runs(block.Runs), margin = Above(block.SpaceBefore) },
    };

    private static List<object> Runs(List<Run> runs) => runs.Select(r => r.Href is null
        ? (object)new { text = r.Text, bold = r.Bold }
        : new { text = r.Text, bold = r.Bold, link = r.Href, color = Accent }).ToList();

    private static object Text(string text, double size, double line, string color, double above) =>
        new { text, fontSize = size, lineHeight = line / size, bold = true, color, margin = Above(above) };

    private static double[] Above(double points) => [0, points, 0, 0];
}
