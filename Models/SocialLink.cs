namespace TajMuhammadPortfolio.Models;

public sealed record SocialLink(
    string Name,
    string Url,
    string Icon,
    string Label,
    bool IsPrimary = false);
