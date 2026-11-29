namespace KeyEventLogger.Models;

/// <summary>
/// Tek bir klavye olayının kaydı. Değiştirilemez (immutable) bir record olarak tasarlanmıştır;
/// oluşturulduktan sonra içeriği değişmez.
/// </summary>
/// <param name="Timestamp">Olayın gerçekleştiği an.</param>
/// <param name="Kind">Olay türü (KeyDown / KeyUp / KeyPress).</param>
/// <param name="KeyName">Okunabilir tuş adı (örn. "A", "Enter", "Boşluk").</param>
/// <param name="KeyCode">Sanal tuş kodu (KeyPress için karakter kodu).</param>
/// <param name="Modifiers">Basılı değiştirici tuşlar (örn. "Ctrl+Shift"), yoksa boş.</param>
/// <param name="Character">KeyPress olayında üretilen karakter, diğer olaylarda null.</param>
public sealed record KeyLogEntry(
    DateTime Timestamp,
    KeyEventKind Kind,
    string KeyName,
    int KeyCode,
    string Modifiers,
    char? Character)
{
    /// <summary>Kayıt dosyasında ve listede kullanılan zaman biçimi.</summary>
    public const string TimeFormat = "yyyy-MM-dd HH:mm:ss.fff";

    /// <summary>KeyDown / KeyUp olayından kayıt oluşturur.</summary>
    public static KeyLogEntry FromKeyEvent(KeyEventKind kind, KeyEventArgs e, DateTime timestamp)
    {
        if (kind == KeyEventKind.KeyPress)
            throw new ArgumentException("KeyPress olayı için FromKeyPress kullanılmalıdır.", nameof(kind));

        return new KeyLogEntry(
            timestamp,
            kind,
            KeyNameFormatter.GetDisplayName(e.KeyCode),
            (int)e.KeyCode,
            KeyNameFormatter.GetModifierText(e.Modifiers),
            Character: null);
    }

    /// <summary>KeyPress olayından kayıt oluşturur.</summary>
    public static KeyLogEntry FromKeyPress(KeyPressEventArgs e, Keys modifiers, DateTime timestamp)
    {
        return new KeyLogEntry(
            timestamp,
            KeyEventKind.KeyPress,
            KeyNameFormatter.GetCharDisplay(e.KeyChar),
            e.KeyChar,
            KeyNameFormatter.GetModifierText(modifiers),
            e.KeyChar);
    }

    /// <summary>Dosyaya yazılacak tek satırlık metin.</summary>
    public string ToLogLine()
    {
        string modifiers = string.IsNullOrEmpty(Modifiers) ? "-" : Modifiers;
        return $"[{Timestamp.ToString(TimeFormat)}] {Kind,-8} | Tuş: {KeyName,-14} | Kod: {KeyCode,3} | Değiştirici: {modifiers}";
    }

    /// <summary>Listede gösterilecek kısa metin.</summary>
    public string ToDisplayLine()
    {
        string modifiers = string.IsNullOrEmpty(Modifiers) ? string.Empty : $"  [{Modifiers}]";
        return $"{Timestamp:HH:mm:ss.fff}  {Kind,-8}  {KeyName,-14} ({KeyCode}){modifiers}";
    }

    public override string ToString() => ToDisplayLine();
}
