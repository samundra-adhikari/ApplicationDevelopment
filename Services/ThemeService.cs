using Microsoft.Maui.Storage;

namespace Coursework.Services;

public class ThemeService
{
    private const string ThemePreferenceKey = "app_is_night_mode";

    public bool IsNight { get; private set; }

    public event Action? OnThemeChanged;

    public ThemeService()
    {
        IsNight = Preferences.Default.Get(ThemePreferenceKey, false);
    }

    public void Toggle()
    {
        IsNight = !IsNight;
        Preferences.Default.Set(ThemePreferenceKey, IsNight);
        OnThemeChanged?.Invoke();
    }
}
