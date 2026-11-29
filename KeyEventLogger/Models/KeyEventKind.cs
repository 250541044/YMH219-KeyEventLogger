namespace KeyEventLogger.Models;

/// <summary>Yakalanan klavye olayının türü.</summary>
public enum KeyEventKind
{
    /// <summary>Tuşa basıldı (Control.KeyDown).</summary>
    KeyDown,

    /// <summary>Tuş bırakıldı (Control.KeyUp).</summary>
    KeyUp,

    /// <summary>Karakter üretildi (Control.KeyPress).</summary>
    KeyPress
}
