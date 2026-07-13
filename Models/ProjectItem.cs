namespace TajMuhammadPortfolio.Models;

public sealed record ProjectItem(
    string Title,
    string Type,
    string ImagePath,
    string Description,
    IReadOnlyList<string> Technologies,
    IReadOnlyList<string> Features,
    string GitHubUrl,
    string LiveDemoUrl,
    string CaseStudyUrl,
    bool IsCompanyProject = true);
