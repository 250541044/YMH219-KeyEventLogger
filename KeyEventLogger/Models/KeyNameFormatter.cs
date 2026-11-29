namespace KeyEventLogger.Models;

/// <summary>
/// <see cref="Keys"/> değerlerini kullanıcı için okunabilir Türkçe adlara çevirir.
/// </summary>
public static class KeyNameFormatter
{
    private static readonly Dictionary<Keys, string> SpecialNames = new()
    {
        [Keys.Space] = "Boşluk",
        [Keys.Return] = "Enter",
        [Keys.Back] = "Backspace",
        [Keys.Tab] = "Tab",
        [Keys.Escape] = "Esc",
        [Keys.Delete] = "Delete",
        [Keys.Insert] = "Insert",
        [Keys.Home] = "Home",
        [Keys.End] = "End",
        [Keys.PageUp] = "PageUp",
        [Keys.PageDown] = "PageDown",
        [Keys.Up] = "Yukarı ↑",
        [Keys.Down] = "Aşağı ↓",
        [Keys.Left] = "Sol ←",
        [Keys.Right] = "Sağ →",
        [Keys.ShiftKey] = "Shift",
        [Keys.LShiftKey] = "Sol Shift",
        [Keys.RShiftKey] = "Sağ Shift",
        [Keys.ControlKey] = "Ctrl",
        [Keys.LControlKey] = "Sol Ctrl",
        [Keys.RControlKey] = "Sağ Ctrl",
        [Keys.Menu] = "Alt",
        [Keys.LMenu] = "Sol Alt",
        [Keys.RMenu] = "Sağ Alt (AltGr)",
        [Keys.LWin] = "Sol Windows",
        [Keys.RWin] = "Sağ Windows",
        [Keys.Apps] = "Menü",
        [Keys.Capital] = "CapsLock",
        [Keys.NumLock] = "NumLock",
        [Keys.Scroll] = "ScrollLock",
        [Keys.PrintScreen] = "PrintScreen",
        [Keys.Pause] = "Pause",
        [Keys.Multiply] = "Num *",
        [Keys.Add] = "Num +",
        [Keys.Subtract] = "Num -",
        [Keys.Divide] = "Num /",
        [Keys.Decimal] = "Num ,",
    };

    /// <summary>Tuş kodunun görünen adını döndürür.</summary>
    public static string GetDisplayName(Keys keyCode)
    {
        if (SpecialNames.TryGetValue(keyCode, out string? name))
            return name;

        // D0..D9 -> "0".."9"
        if (keyCode is >= Keys.D0 and <= Keys.D9)
            return ((char)('0' + (keyCode - Keys.D0))).ToString();

        // NumPad0..NumPad9 -> "Num 0".."Num 9"
        if (keyCode is >= Keys.NumPad0 and <= Keys.NumPad9)
            return $"Num {keyCode - Keys.NumPad0}";

        // Türkçe Q klavyedeki ğ, ü, ş, i, ö, ç gibi tuşlar Oem* kodlarıyla gelir.
        // Bu tuşların etikette yazan karakteri, etkin klavye düzeninden okunur.
        if (keyCode.ToString().StartsWith("Oem", StringComparison.Ordinal))
        {
            char c = GetLayoutCharacter(keyCode);
            return c != '\0' ? char.ToUpper(c, TurkishCulture).ToString() : $"OEM ({(int)keyCode})";
        }

        return keyCode.ToString();
    }

    private static readonly System.Globalization.CultureInfo TurkishCulture = new("tr-TR");

    /// <summary>
    /// Sanal tuş kodunun, etkin klavye düzenindeki karşılığı olan karakteri döndürür
    /// (Win32 MapVirtualKey, MAPVK_VK_TO_CHAR). Karşılığı yoksa '\0' döner.
    /// </summary>
    private static char GetLayoutCharacter(Keys keyCode)
    {
        const uint MapVkToChar = 2;
        uint result = NativeMethods.MapVirtualKey((uint)keyCode, MapVkToChar) & 0x7FFF;
        char c = (char)result;
        return result == 0 || char.IsControl(c) ? '\0' : c;
    }

    /// <summary>Basılı değiştirici tuşları "Ctrl+Shift+Alt" biçiminde döndürür.</summary>
    public static string GetModifierText(Keys modifiers)
    {
        var parts = new List<string>(3);
        if (modifiers.HasFlag(Keys.Control)) parts.Add("Ctrl");
        if (modifiers.HasFlag(Keys.Shift)) parts.Add("Shift");
        if (modifiers.HasFlag(Keys.Alt)) parts.Add("Alt");
        return string.Join("+", parts);
    }

    /// <summary>KeyPress karakterini gösterilebilir hale getirir (kontrol karakterleri adlandırılır).</summary>
    public static string GetCharDisplay(char c) => c switch
    {
        '\b' => "'\\b' (Backspace)",
        '\r' => "'\\r' (Enter)",
        '\n' => "'\\n'",
        '\t' => "'\\t' (Tab)",
        ' ' => "' ' (Boşluk)",
        (char)27 => "Esc",
        _ when char.IsControl(c) => $"Kontrol (0x{(int)c:X2})",
        _ => $"'{c}'"
    };
}
