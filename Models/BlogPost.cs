namespace TajMuhammadPortfolio.Models;

public sealed record BlogPost(
    string Title,
    string Category,
    string Summary,
    string ReadTime,
    string Url);
