namespace TajMuhammadPortfolio.Models;

public sealed record CertificateItem(
    string Title,
    string Issuer,
    string Status,
    string ImagePath,
    string Url);
