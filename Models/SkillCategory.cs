namespace TajMuhammadPortfolio.Models;

public sealed record SkillCategory(
    string Title,
    string Icon,
    string Description,
    IReadOnlyList<SkillItem> Skills);

public sealed record SkillItem(
    string Name,
    int Level,
    string Accent = "teal");
