using System.Runtime.InteropServices;

namespace KeyEventLogger.Models;

/// <summary>
/// Kullanılan tek Win32 API çağrısı. Yalnızca bir tuş kodunun klavye düzenindeki
/// karakter karşılığını sorgular; klavye kancası (hook) veya başka bir izleme işlevi İÇERMEZ.
/// </summary>
internal static class NativeMethods
{
    [DllImport("user32.dll", EntryPoint = "MapVirtualKeyW", ExactSpelling = true)]
    internal static extern uint MapVirtualKey(uint uCode, uint uMapType);
}
