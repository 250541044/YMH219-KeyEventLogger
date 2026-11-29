using System.Text;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Kayıtları yerel bir .txt dosyasına yazar. Yalnızca kullanıcının seçtiği yere,
/// kullanıcı "Kaydet" dediğinde yazılır; hiçbir veri ağ üzerinden gönderilmez.
/// </summary>
public static class LogFileService
{
    /// <summary>Kaydetme penceresinde önerilecek varsayılan dosya adı.</summary>
    public static string SuggestFileName(DateTime now) => $"tus_kayitlari_{now:yyyyMMdd_HHmmss}.txt";

    /// <summary>
    /// Kayıtları UTF-8 kodlamasıyla dosyaya yazar.
    /// </summary>
    /// <exception cref="IOException">Dosya yazılamazsa.</exception>
    /// <exception cref="UnauthorizedAccessException">Klasöre yazma izni yoksa.</exception>
    public static void Save(string path, IEnumerable<KeyLogEntry> entries, string? filterDescription = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(entries);

        List<KeyLogEntry> list = entries.ToList();

        using var writer = new StreamWriter(path, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        writer.WriteLine("==================================================================");
        writer.WriteLine(" Key Event Logger - Klavye Olay Kayıtları (YMH219 Eğitsel Uygulama)");
        writer.WriteLine("==================================================================");
        writer.WriteLine($" Oluşturulma zamanı : {DateTime.Now.ToString(KeyLogEntry.TimeFormat)}");
        writer.WriteLine($" Kayıt sayısı       : {list.Count}");
        writer.WriteLine($" Filtre             : {filterDescription ?? "Yok (tüm kayıtlar)"}");
        writer.WriteLine("------------------------------------------------------------------");

        foreach (KeyLogEntry entry in list)
        {
            writer.WriteLine(entry.ToLogLine());
        }
    }
}
