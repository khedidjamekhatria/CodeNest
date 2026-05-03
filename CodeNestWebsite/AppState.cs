namespace CodeNest;

public class AppState
{
    private bool _isDarkMode = false;
    private string _currentLanguage = "ar";

    public bool IsDarkMode
    {
        get => _isDarkMode;
        set
        {
            _isDarkMode = value;
            OnChange?.Invoke();
        }
    }

    public string CurrentLanguage
    {
        get => _currentLanguage;
        set
        {
            _currentLanguage = value;
            OnChange?.Invoke();
        }
    }

    public bool IsRTL => CurrentLanguage == "ar";

    public event Action? OnChange;
}
