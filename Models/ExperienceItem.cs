namespace TajMuhammadPortfolio.Models;

public sealed record ExperienceItem(
    string Role,
    string Company,
    string Period,
    string Location,
    string Summary,
    IReadOnlyList<string> Highlights,
    IReadOnlyList<string> Technologies);
