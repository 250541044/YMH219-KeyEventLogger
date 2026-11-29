using KeyEventLogger.Models;
using KeyEventLogger.Services;

namespace KeyEventLogger;

/// <summary>
/// Ana pencere. Formun KeyPreview özelliği açık olduğu için pencere içindeki hangi
/// kontrol odakta olursa olsun KeyDown / KeyUp / KeyPress olayları önce forma gelir.
/// GÜVENLİK SINIRI: Yalnızca bu pencere aktifken olay yakalanır. Global klavye kancası
/// (hook), arka planda çalışma, otomatik başlatma veya ağ üzerinden gönderim YOKTUR.
/// </summary>
public partial class MainForm : Form
{
    private const int TopKeyCount = 10;

    private readonly KeyEventRecorder _recorder = new();
    private (DateTime From, DateTime To)? _activeFilter;
    private bool _blinkOn;

    public MainForm()
    {
        InitializeComponent();

        // Satır yüksekliğini yazı tipine göre ayarla (yüksek DPI ekranlarda harflerin kesilmemesi için).
        lstLog.ItemHeight = lstLog.Font.Height + 4;
        lstTopKeys.ItemHeight = lstTopKeys.Font.Height + 8;

        _recorder.EntryRecorded += Recorder_EntryRecorded;
        _recorder.RecordingStateChanged += (_, _) => UpdateRecordingIndicator();
        _recorder.Cleared += (_, _) => RefreshAll();

        ResetFilterPickers();
        UpdateRecordingIndicator();
        UpdateStatistics();
    }

    private void MainForm_Shown(object? sender, EventArgs e) => txtPlayground.Focus();

    // =================================================================
    // Klavye olayları (yalnızca bu form aktifken tetiklenir)
    // =================================================================

    private void MainForm_KeyDown(object? sender, KeyEventArgs e) =>
        TryRecord(chkKeyDown, () => KeyLogEntry.FromKeyEvent(KeyEventKind.KeyDown, e, DateTime.Now));

    private void MainForm_KeyUp(object? sender, KeyEventArgs e) =>
        TryRecord(chkKeyUp, () => KeyLogEntry.FromKeyEvent(KeyEventKind.KeyUp, e, DateTime.Now));

    private void MainForm_KeyPress(object? sender, KeyPressEventArgs e) =>
        TryRecord(chkKeyPress, () => KeyLogEntry.FromKeyPress(e, ModifierKeys, DateTime.Now));

    /// <summary>
    /// Kayıt açıksa ve ilgili olay türü seçiliyse olayı kaydeder.
    /// Parola alanı odaktaysa hiçbir şey kaydedilmez.
    /// </summary>
    private void TryRecord(CheckBox eventTypeFilter, Func<KeyLogEntry> createEntry)
    {
        if (!_recorder.IsRecording || !eventTypeFilter.Checked)
            return;

        if (IsSensitiveInputFocused())
        {
            SetStatus("Parola alanındaki tuş girişleri güvenlik gereği kaydedilmez.");
            return;
        }

        _recorder.Record(createEntry());
    }

    /// <summary>Odaktaki kontrol bir parola kutusu mu?</summary>
    private bool IsSensitiveInputFocused()
    {
        Control? focused = ActiveControl;
        while (focused is ContainerControl container && container.ActiveControl is not null)
            focused = container.ActiveControl;

        return focused is TextBox { UseSystemPasswordChar: true } or TextBox { PasswordChar: not '\0' };
    }

    private void Recorder_EntryRecorded(object? sender, KeyLogEntry entry)
    {
        if (IsVisibleUnderFilter(entry))
        {
            lstLog.Items.Add(entry);
            lstLog.TopIndex = Math.Max(0, lstLog.Items.Count - 1);
        }

        UpdateCountLabel();
        if (entry.Kind == KeyEventKind.KeyDown)
            UpdateStatistics();
    }

    // =================================================================
    // Butonlar
    // =================================================================

    private void btnStart_Click(object? sender, EventArgs e)
    {
        _recorder.Start();
        SetStatus("Kayıt başlatıldı. Bu pencere aktifken basılan tuşlar listelenecek.");
        txtPlayground.Focus();
    }

    private void btnStop_Click(object? sender, EventArgs e)
    {
        _recorder.Stop();
        SetStatus($"Kayıt durduruldu. Toplam {_recorder.Entries.Count} olay kaydedildi.");
        txtPlayground.Focus();
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        int count = _recorder.Entries.Count;
        if (count > 0 && _recorder.HasUnsavedEntries)
        {
            DialogResult answer = MessageBox.Show(
                $"Kaydedilmemiş {count} kayıt silinecek. Devam etmek istiyor musunuz?",
                "Kayıtları Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
        }

        _recorder.Clear();
        txtPlayground.Clear();
        SetStatus($"{count} kayıt ekrandan temizlendi.");
        txtPlayground.Focus();
    }

    private void btnSave_Click(object? sender, EventArgs e) => SaveToFile();

    /// <summary>Ekranda görünen kayıtları kullanıcının seçtiği .txt dosyasına yazar.</summary>
    /// <returns>Kayıt başarılı olduysa true.</returns>
    private bool SaveToFile()
    {
        List<KeyLogEntry> entries = lstLog.Items.Cast<KeyLogEntry>().ToList();
        if (entries.Count == 0)
        {
            MessageBox.Show("Kaydedilecek kayıt bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        saveFileDialog.FileName = LogFileService.SuggestFileName(DateTime.Now);
        if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
            return false;

        try
        {
            LogFileService.Save(saveFileDialog.FileName, entries, DescribeFilter());
            if (_activeFilter is null)
                _recorder.MarkAsSaved();

            SetStatus($"{entries.Count} kayıt dosyaya yazıldı: {saveFileDialog.FileName}");
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus("Dosya kaydedilemedi.");
            return false;
        }
        finally
        {
            txtPlayground.Focus();
        }
    }

    private void EventFilter_CheckedChanged(object? sender, EventArgs e)
    {
        if (!chkKeyDown.Checked && !chkKeyUp.Checked && !chkKeyPress.Checked)
            SetStatus("Uyarı: Hiçbir olay türü seçili değil, kayıt açık olsa bile hiçbir şey kaydedilmeyecek.");
        txtPlayground.Focus();
    }

    // =================================================================
    // Tarih / saat filtresi
    // =================================================================

    private void btnFilter_Click(object? sender, EventArgs e)
    {
        DateTime from = dtpFrom.Value;
        DateTime to = dtpTo.Value;
        if (from > to)
        {
            MessageBox.Show("Başlangıç zamanı bitiş zamanından sonra olamaz.", "Geçersiz Aralık",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _activeFilter = (from, to);
        RefreshLogList();
        lblFilterInfo.Text = $"Filtre aktif: {lstLog.Items.Count} kayıt gösteriliyor";
        lblFilterInfo.ForeColor = Color.DarkOrange;
        SetStatus($"Filtre uygulandı: {DescribeFilter()}");
    }

    private void btnClearFilter_Click(object? sender, EventArgs e)
    {
        _activeFilter = null;
        ResetFilterPickers();
        RefreshLogList();
        lblFilterInfo.Text = "Filtre yok — tüm kayıtlar gösteriliyor";
        lblFilterInfo.ForeColor = Color.DimGray;
        SetStatus("Filtre kaldırıldı.");
    }

    private void ResetFilterPickers()
    {
        dtpFrom.Value = DateTime.Today;
        dtpTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
    }

    private bool IsVisibleUnderFilter(KeyLogEntry entry) =>
        _activeFilter is not { } f || (entry.Timestamp >= f.From && entry.Timestamp <= f.To);

    private string? DescribeFilter() =>
        _activeFilter is { } f ? $"{f.From:dd.MM.yyyy HH:mm:ss} - {f.To:dd.MM.yyyy HH:mm:ss}" : null;

    // =================================================================
    // Arayüz güncellemeleri
    // =================================================================

    private void RefreshAll()
    {
        RefreshLogList();
        UpdateStatistics();
    }

    private void RefreshLogList()
    {
        IEnumerable<KeyLogEntry> entries = _activeFilter is { } f
            ? _recorder.Filter(f.From, f.To)
            : _recorder.Entries;

        lstLog.BeginUpdate();
        lstLog.Items.Clear();
        foreach (KeyLogEntry entry in entries)
            lstLog.Items.Add(entry);
        lstLog.EndUpdate();

        if (lstLog.Items.Count > 0)
            lstLog.TopIndex = lstLog.Items.Count - 1;
        UpdateCountLabel();
    }

    private void UpdateRecordingIndicator()
    {
        bool recording = _recorder.IsRecording;
        lblRecordingState.Text = recording ? "KAYIT AÇIK" : "KAYIT KAPALI";
        lblRecordingState.ForeColor = recording ? Color.FromArgb(207, 34, 46) : Color.DimGray;
        btnStart.Enabled = !recording;
        btnStop.Enabled = recording;
        Text = recording
            ? "● KAYIT AÇIK — Key Event Logger"
            : "Key Event Logger — Eğitsel Klavye Olay Kaydedici";
        _blinkOn = recording;
        pnlIndicator.Invalidate();
    }

    private void UpdateStatistics()
    {
        lblTotalKeys.Text = $"Toplam tuş basımı: {_recorder.TotalKeyPresses}";
        lblTotalEvents.Text = $"Toplam olay: {_recorder.Entries.Count}";

        lstTopKeys.BeginUpdate();
        lstTopKeys.Items.Clear();
        foreach (KeyValuePair<string, int> item in _recorder.GetTopKeys(TopKeyCount))
            lstTopKeys.Items.Add(item);
        lstTopKeys.EndUpdate();

        UpdateDurationLabels();
    }

    private void UpdateDurationLabels()
    {
        TimeSpan duration = _recorder.RecordingDuration;
        lblDuration.Text = $"Kayıt süresi: {duration:hh\\:mm\\:ss}";
        double perMinute = duration.TotalSeconds >= 1 ? _recorder.TotalKeyPresses / duration.TotalMinutes : 0;
        lblKeysPerMinute.Text = $"Dakikadaki tuş: {perMinute:0}";
    }

    private void UpdateCountLabel()
    {
        lblTotalEvents.Text = $"Toplam olay: {_recorder.Entries.Count}";
        lblCount.Text = _activeFilter is null
            ? $"{_recorder.Entries.Count} kayıt"
            : $"{lstLog.Items.Count} / {_recorder.Entries.Count} kayıt";
    }

    private void SetStatus(string message) => lblStatus.Text = message;

    private void uiTimer_Tick(object? sender, EventArgs e)
    {
        if (!_recorder.IsRecording) return;

        // Kayıt açıkken gösterge yanıp söner ve süre güncellenir.
        _blinkOn = !_blinkOn;
        pnlIndicator.Invalidate();
        UpdateDurationLabels();
    }

    private void MainForm_Activated(object? sender, EventArgs e)
    {
        lblFocusState.Text = "Pencere odakta — olaylar yakalanabilir";
        lblFocusState.ForeColor = Color.SeaGreen;
    }

    private void MainForm_Deactivate(object? sender, EventArgs e)
    {
        lblFocusState.Text = "Pencere odakta değil — hiçbir tuş yakalanmıyor";
        lblFocusState.ForeColor = Color.DarkOrange;
    }

    // =================================================================
    // Özel çizimler
    // =================================================================

    private void pnlIndicator_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Color color = _recorder.IsRecording
            ? (_blinkOn ? Color.FromArgb(230, 30, 40) : Color.FromArgb(120, 20, 25))
            : Color.Silver;

        using var brush = new SolidBrush(color);
        e.Graphics.FillEllipse(brush, 2, 2, pnlIndicator.Width - 5, pnlIndicator.Height - 5);
        using var pen = new Pen(Color.FromArgb(80, 0, 0, 0), 1.5f);
        e.Graphics.DrawEllipse(pen, 2, 2, pnlIndicator.Width - 5, pnlIndicator.Height - 5);
    }

    private void lstLog_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;

        var entry = (KeyLogEntry)lstLog.Items[e.Index];
        bool selected = (e.State & DrawItemState.Selected) != 0;

        Color back = selected ? SystemColors.Highlight
            : e.Index % 2 == 1 ? Color.FromArgb(246, 248, 252) : lstLog.BackColor;
        using (var backBrush = new SolidBrush(back))
            e.Graphics.FillRectangle(backBrush, e.Bounds);

        Color fore = selected ? SystemColors.HighlightText : entry.Kind switch
        {
            KeyEventKind.KeyDown => Color.FromArgb(0, 90, 180),
            KeyEventKind.KeyUp => Color.FromArgb(110, 110, 110),
            _ => Color.FromArgb(20, 130, 60)
        };

        TextRenderer.DrawText(e.Graphics, entry.ToDisplayLine(), e.Font, e.Bounds, fore,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
    }

    private void lstTopKeys_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;

        e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds);
        var item = (KeyValuePair<string, int>)lstTopKeys.Items[e.Index];
        int max = ((KeyValuePair<string, int>)lstTopKeys.Items[0]).Value;

        // Kullanım sayısına göre orantılı çubuk
        int barMaxWidth = e.Bounds.Width - 4;
        int barWidth = Math.Max(4, (int)(barMaxWidth * (item.Value / (double)Math.Max(1, max))));
        var barRect = new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 3, barWidth, e.Bounds.Height - 6);
        using (var barBrush = new SolidBrush(Color.FromArgb(60, 0, 120, 215)))
            e.Graphics.FillRectangle(barBrush, barRect);

        string text = $"{e.Index + 1}. {item.Key}";
        var textRect = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 50, e.Bounds.Height);
        TextRenderer.DrawText(e.Graphics, text, lstTopKeys.Font, textRect, Color.Black,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(e.Graphics, item.Value.ToString(), lstTopKeys.Font, e.Bounds, Color.FromArgb(0, 70, 150),
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
    }

    // =================================================================
    // Kapanış
    // =================================================================

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_recorder.HasUnsavedEntries || _recorder.Entries.Count == 0) return;

        DialogResult answer = MessageBox.Show(
            $"Kaydedilmemiş {_recorder.Entries.Count} kayıt var. Kapatmadan önce .txt dosyasına kaydetmek ister misiniz?",
            "Çıkış", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        if (answer == DialogResult.Cancel || (answer == DialogResult.Yes && !SaveToFile()))
            e.Cancel = true;
    }
}
