namespace TajMuhammadPortfolio.Services;

public sealed class ImagePreviewService
{
    public event Action? OnChange;

    public bool IsOpen { get; private set; }
    public string ImageUrl { get; private set; } = string.Empty;
    public string ImageAlt { get; private set; } = string.Empty;

    public void Open(string imageUrl, string imageAlt)
    {
        ImageUrl = imageUrl;
        ImageAlt = imageAlt;
        IsOpen = true;
        OnChange?.Invoke();
    }

    public void Close()
    {
        IsOpen = false;
        ImageUrl = string.Empty;
        ImageAlt = string.Empty;
        OnChange?.Invoke();
    }
}
