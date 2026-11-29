using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Klavye olay kayıtlarını bellekte tutan, kayıt durumunu (başlat/durdur) yöneten
/// ve istatistik/filtreleme sağlayan sınıf. Arayüzden bağımsızdır.
/// </summary>
public sealed class KeyEventRecorder
{
    private readonly List<KeyLogEntry> _entries = new();
    private readonly Dictionary<string, int> _keyDownCounts = new();
    private DateTime? _sessionStartedAt;
    private TimeSpan _previousSessionsDuration;

    /// <summary>Yeni bir kayıt eklendiğinde tetiklenir.</summary>
    public event EventHandler<KeyLogEntry>? EntryRecorded;

    /// <summary>Kayıt başlatıldığında veya durdurulduğunda tetiklenir.</summary>
    public event EventHandler? RecordingStateChanged;

    /// <summary>Tüm kayıtlar temizlendiğinde tetiklenir.</summary>
    public event EventHandler? Cleared;

    /// <summary>Şu anda kayıt yapılıyor mu?</summary>
    public bool IsRecording { get; private set; }

    /// <summary>Kaydedilmiş tüm olaylar (salt okunur).</summary>
    public IReadOnlyList<KeyLogEntry> Entries => _entries;

    /// <summary>Toplam KeyDown (tuşa basma) sayısı.</summary>
    public int TotalKeyPresses { get; private set; }

    /// <summary>Son kaydedilmeyen değişiklik var mı? (Dosyaya kaydedildikten sonra false olur.)</summary>
    public bool HasUnsavedEntries { get; private set; }

    /// <summary>Toplam kayıt süresi (durdurulan oturumlar + devam eden oturum).</summary>
    public TimeSpan RecordingDuration =>
        _previousSessionsDuration + (_sessionStartedAt is { } start ? DateTime.Now - start : TimeSpan.Zero);

    public void Start()
    {
        if (IsRecording) return;
        IsRecording = true;
        _sessionStartedAt = DateTime.Now;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Stop()
    {
        if (!IsRecording) return;
        IsRecording = false;
        if (_sessionStartedAt is { } start)
            _previousSessionsDuration += DateTime.Now - start;
        _sessionStartedAt = null;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Kayıt açıksa olayı listeye ekler.
    /// </summary>
    /// <returns>Olay kaydedildiyse true, kayıt kapalıysa false.</returns>
    public bool Record(KeyLogEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        if (!IsRecording) return false;

        _entries.Add(entry);
        HasUnsavedEntries = true;

        if (entry.Kind == KeyEventKind.KeyDown)
        {
            TotalKeyPresses++;
            _keyDownCounts[entry.KeyName] = _keyDownCounts.GetValueOrDefault(entry.KeyName) + 1;
        }

        EntryRecorded?.Invoke(this, entry);
        return true;
    }

    /// <summary>Tüm kayıtları ve istatistikleri sıfırlar.</summary>
    public void Clear()
    {
        _entries.Clear();
        _keyDownCounts.Clear();
        TotalKeyPresses = 0;
        HasUnsavedEntries = false;
        _previousSessionsDuration = TimeSpan.Zero;
        if (IsRecording) _sessionStartedAt = DateTime.Now;
        Cleared?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Kayıtlar dosyaya yazıldıktan sonra çağrılır.</summary>
    public void MarkAsSaved() => HasUnsavedEntries = false;

    /// <summary>En sık basılan tuşları çoktan aza sıralı döndürür.</summary>
    public IReadOnlyList<KeyValuePair<string, int>> GetTopKeys(int count) =>
        _keyDownCounts
            .OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key, StringComparer.CurrentCulture)
            .Take(count)
            .ToList();

    /// <summary>Belirtilen zaman aralığındaki (uçlar dahil) kayıtları döndürür.</summary>
    public IReadOnlyList<KeyLogEntry> Filter(DateTime from, DateTime to)
    {
        if (from > to)
            throw new ArgumentException("Başlangıç zamanı bitiş zamanından sonra olamaz.");

        return _entries.Where(e => e.Timestamp >= from && e.Timestamp <= to).ToList();
    }
}
