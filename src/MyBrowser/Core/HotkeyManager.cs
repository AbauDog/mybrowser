namespace MyBrowser.Core;

public static class HotkeyManager
{
    /// <summary>
    /// Checks if the pressed key is the toggle key (Esc)
    /// </summary>
    public static bool IsToggleKey(Keys keyData)
    {
        // Ignore modifiers (Control, Shift, Alt)
        return (keyData & Keys.KeyCode) == Keys.F1;
    }
}
