namespace KeyEventLogger;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlToolbar = new Panel();
        btnStart = new Button();
        btnStop = new Button();
        btnClear = new Button();
        btnSave = new Button();
        pnlIndicator = new Panel();
        lblRecordingState = new Label();
        lblFocusState = new Label();
        grpPlayground = new GroupBox();
        lblPlaygroundHint = new Label();
        txtPlayground = new TextBox();
        grpPassword = new GroupBox();
        lblPasswordInfo = new Label();
        txtPassword = new TextBox();
        grpEvents = new GroupBox();
        chkKeyDown = new CheckBox();
        chkKeyUp = new CheckBox();
        chkKeyPress = new CheckBox();
        grpFilter = new GroupBox();
        lblFrom = new Label();
        dtpFrom = new DateTimePicker();
        lblTo = new Label();
        dtpTo = new DateTimePicker();
        btnFilter = new Button();
        btnClearFilter = new Button();
        lblFilterInfo = new Label();
        grpLog = new GroupBox();
        lstLog = new ListBox();
        lblLegend = new Label();
        grpStats = new GroupBox();
        lblTotalKeys = new Label();
        lblTotalEvents = new Label();
        lblDuration = new Label();
        lblKeysPerMinute = new Label();
        lblTopKeys = new Label();
        lstTopKeys = new ListBox();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        lblCount = new ToolStripStatusLabel();
        uiTimer = new System.Windows.Forms.Timer(components);
        saveFileDialog = new SaveFileDialog();
        pnlToolbar.SuspendLayout();
        grpPlayground.SuspendLayout();
        grpPassword.SuspendLayout();
        grpEvents.SuspendLayout();
        grpFilter.SuspendLayout();
        grpLog.SuspendLayout();
        grpStats.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // pnlToolbar
        //
        pnlToolbar.BackColor = Color.FromArgb(243, 245, 249);
        pnlToolbar.Controls.Add(btnStart);
        pnlToolbar.Controls.Add(btnStop);
        pnlToolbar.Controls.Add(btnClear);
        pnlToolbar.Controls.Add(btnSave);
        pnlToolbar.Controls.Add(pnlIndicator);
        pnlToolbar.Controls.Add(lblRecordingState);
        pnlToolbar.Controls.Add(lblFocusState);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 0);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Size = new Size(1000, 64);
        pnlToolbar.TabIndex = 0;
        //
        // btnStart
        //
        btnStart.BackColor = Color.FromArgb(46, 160, 67);
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnStart.ForeColor = Color.White;
        btnStart.Location = new Point(12, 14);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(110, 36);
        btnStart.TabIndex = 0;
        btnStart.TabStop = false;
        btnStart.Text = "▶  Başlat";
        btnStart.UseVisualStyleBackColor = false;
        btnStart.Click += btnStart_Click;
        //
        // btnStop
        //
        btnStop.BackColor = Color.FromArgb(207, 34, 46);
        btnStop.FlatStyle = FlatStyle.Flat;
        btnStop.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnStop.ForeColor = Color.White;
        btnStop.Location = new Point(128, 14);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(110, 36);
        btnStop.TabIndex = 1;
        btnStop.TabStop = false;
        btnStop.Text = "■  Durdur";
        btnStop.UseVisualStyleBackColor = false;
        btnStop.Click += btnStop_Click;
        //
        // btnClear
        //
        btnClear.Font = new Font("Segoe UI", 10F);
        btnClear.Location = new Point(244, 14);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(110, 36);
        btnClear.TabIndex = 2;
        btnClear.TabStop = false;
        btnClear.Text = "Temizle";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        //
        // btnSave
        //
        btnSave.Font = new Font("Segoe UI", 10F);
        btnSave.Location = new Point(360, 14);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(130, 36);
        btnSave.TabIndex = 3;
        btnSave.TabStop = false;
        btnSave.Text = "Kaydet (.txt)";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        //
        // pnlIndicator
        //
        pnlIndicator.Location = new Point(520, 18);
        pnlIndicator.Name = "pnlIndicator";
        pnlIndicator.Size = new Size(28, 28);
        pnlIndicator.TabIndex = 4;
        pnlIndicator.Paint += pnlIndicator_Paint;
        //
        // lblRecordingState
        //
        lblRecordingState.AutoSize = true;
        lblRecordingState.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblRecordingState.ForeColor = Color.DimGray;
        lblRecordingState.Location = new Point(556, 11);
        lblRecordingState.Name = "lblRecordingState";
        lblRecordingState.Size = new Size(118, 21);
        lblRecordingState.TabIndex = 5;
        lblRecordingState.Text = "KAYIT KAPALI";
        //
        // lblFocusState
        //
        lblFocusState.AutoSize = true;
        lblFocusState.ForeColor = Color.SeaGreen;
        lblFocusState.Location = new Point(557, 36);
        lblFocusState.Name = "lblFocusState";
        lblFocusState.Size = new Size(227, 15);
        lblFocusState.TabIndex = 6;
        lblFocusState.Text = "Pencere odakta — olaylar yakalanabilir";
        //
        // grpPlayground
        //
        grpPlayground.Controls.Add(lblPlaygroundHint);
        grpPlayground.Controls.Add(txtPlayground);
        grpPlayground.Location = new Point(12, 76);
        grpPlayground.Name = "grpPlayground";
        grpPlayground.Size = new Size(260, 232);
        grpPlayground.TabIndex = 1;
        grpPlayground.TabStop = false;
        grpPlayground.Text = "Deneme Alanı";
        //
        // lblPlaygroundHint
        //
        lblPlaygroundHint.ForeColor = Color.DimGray;
        lblPlaygroundHint.Location = new Point(10, 20);
        lblPlaygroundHint.Name = "lblPlaygroundHint";
        lblPlaygroundHint.Size = new Size(240, 34);
        lblPlaygroundHint.TabIndex = 0;
        lblPlaygroundHint.Text = "Kayıt açıkken bu pencerede bastığınız tuşlar sağdaki listeye eklenir.";
        //
        // txtPlayground
        //
        txtPlayground.AcceptsReturn = true;
        txtPlayground.AcceptsTab = true;
        txtPlayground.Font = new Font("Segoe UI", 10F);
        txtPlayground.Location = new Point(10, 58);
        txtPlayground.Multiline = true;
        txtPlayground.Name = "txtPlayground";
        txtPlayground.ScrollBars = ScrollBars.Vertical;
        txtPlayground.Size = new Size(240, 162);
        txtPlayground.TabIndex = 1;
        //
        // grpPassword
        //
        grpPassword.Controls.Add(lblPasswordInfo);
        grpPassword.Controls.Add(txtPassword);
        grpPassword.Location = new Point(12, 314);
        grpPassword.Name = "grpPassword";
        grpPassword.Size = new Size(260, 76);
        grpPassword.TabIndex = 2;
        grpPassword.TabStop = false;
        grpPassword.Text = "Hassas Alan";
        //
        // lblPasswordInfo
        //
        lblPasswordInfo.AutoSize = true;
        lblPasswordInfo.ForeColor = Color.DimGray;
        lblPasswordInfo.Location = new Point(10, 20);
        lblPasswordInfo.Name = "lblPasswordInfo";
        lblPasswordInfo.Size = new Size(232, 15);
        lblPasswordInfo.TabIndex = 0;
        lblPasswordInfo.Text = "Parola alanı (güvenlik gereği kaydedilmez):";
        //
        // txtPassword
        //
        txtPassword.Location = new Point(10, 42);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(240, 23);
        txtPassword.TabIndex = 1;
        txtPassword.UseSystemPasswordChar = true;
        //
        // grpEvents
        //
        grpEvents.Controls.Add(chkKeyDown);
        grpEvents.Controls.Add(chkKeyUp);
        grpEvents.Controls.Add(chkKeyPress);
        grpEvents.Location = new Point(12, 396);
        grpEvents.Name = "grpEvents";
        grpEvents.Size = new Size(260, 56);
        grpEvents.TabIndex = 3;
        grpEvents.TabStop = false;
        grpEvents.Text = "Yakalanacak Olaylar";
        //
        // chkKeyDown
        //
        chkKeyDown.AutoSize = true;
        chkKeyDown.Checked = true;
        chkKeyDown.CheckState = CheckState.Checked;
        chkKeyDown.ForeColor = Color.FromArgb(0, 90, 180);
        chkKeyDown.Location = new Point(10, 24);
        chkKeyDown.Name = "chkKeyDown";
        chkKeyDown.Size = new Size(76, 19);
        chkKeyDown.TabIndex = 0;
        chkKeyDown.TabStop = false;
        chkKeyDown.Text = "KeyDown";
        chkKeyDown.UseVisualStyleBackColor = true;
        chkKeyDown.CheckedChanged += EventFilter_CheckedChanged;
        //
        // chkKeyUp
        //
        chkKeyUp.AutoSize = true;
        chkKeyUp.Checked = true;
        chkKeyUp.CheckState = CheckState.Checked;
        chkKeyUp.ForeColor = Color.FromArgb(110, 110, 110);
        chkKeyUp.Location = new Point(95, 24);
        chkKeyUp.Name = "chkKeyUp";
        chkKeyUp.Size = new Size(60, 19);
        chkKeyUp.TabIndex = 1;
        chkKeyUp.TabStop = false;
        chkKeyUp.Text = "KeyUp";
        chkKeyUp.UseVisualStyleBackColor = true;
        chkKeyUp.CheckedChanged += EventFilter_CheckedChanged;
        //
        // chkKeyPress
        //
        chkKeyPress.AutoSize = true;
        chkKeyPress.Checked = true;
        chkKeyPress.CheckState = CheckState.Checked;
        chkKeyPress.ForeColor = Color.FromArgb(20, 130, 60);
        chkKeyPress.Location = new Point(170, 24);
        chkKeyPress.Name = "chkKeyPress";
        chkKeyPress.Size = new Size(70, 19);
        chkKeyPress.TabIndex = 2;
        chkKeyPress.TabStop = false;
        chkKeyPress.Text = "KeyPress";
        chkKeyPress.UseVisualStyleBackColor = true;
        chkKeyPress.CheckedChanged += EventFilter_CheckedChanged;
        //
        // grpFilter
        //
        grpFilter.Controls.Add(lblFrom);
        grpFilter.Controls.Add(dtpFrom);
        grpFilter.Controls.Add(lblTo);
        grpFilter.Controls.Add(dtpTo);
        grpFilter.Controls.Add(btnFilter);
        grpFilter.Controls.Add(btnClearFilter);
        grpFilter.Controls.Add(lblFilterInfo);
        grpFilter.Location = new Point(12, 458);
        grpFilter.Name = "grpFilter";
        grpFilter.Size = new Size(260, 150);
        grpFilter.TabIndex = 4;
        grpFilter.TabStop = false;
        grpFilter.Text = "Tarih / Saat Aralığına Göre Filtre";
        //
        // lblFrom
        //
        lblFrom.AutoSize = true;
        lblFrom.Location = new Point(10, 26);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(61, 15);
        lblFrom.TabIndex = 0;
        lblFrom.Text = "Başlangıç:";
        //
        // dtpFrom
        //
        dtpFrom.CustomFormat = "dd.MM.yyyy HH:mm:ss";
        dtpFrom.Format = DateTimePickerFormat.Custom;
        dtpFrom.Location = new Point(80, 22);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.ShowUpDown = true;
        dtpFrom.Size = new Size(170, 23);
        dtpFrom.TabIndex = 1;
        //
        // lblTo
        //
        lblTo.AutoSize = true;
        lblTo.Location = new Point(10, 58);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(36, 15);
        lblTo.TabIndex = 2;
        lblTo.Text = "Bitiş:";
        //
        // dtpTo
        //
        dtpTo.CustomFormat = "dd.MM.yyyy HH:mm:ss";
        dtpTo.Format = DateTimePickerFormat.Custom;
        dtpTo.Location = new Point(80, 54);
        dtpTo.Name = "dtpTo";
        dtpTo.ShowUpDown = true;
        dtpTo.Size = new Size(170, 23);
        dtpTo.TabIndex = 3;
        //
        // btnFilter
        //
        btnFilter.Location = new Point(10, 88);
        btnFilter.Name = "btnFilter";
        btnFilter.Size = new Size(115, 30);
        btnFilter.TabIndex = 4;
        btnFilter.TabStop = false;
        btnFilter.Text = "Filtrele";
        btnFilter.UseVisualStyleBackColor = true;
        btnFilter.Click += btnFilter_Click;
        //
        // btnClearFilter
        //
        btnClearFilter.Location = new Point(135, 88);
        btnClearFilter.Name = "btnClearFilter";
        btnClearFilter.Size = new Size(115, 30);
        btnClearFilter.TabIndex = 5;
        btnClearFilter.TabStop = false;
        btnClearFilter.Text = "Filtreyi Kaldır";
        btnClearFilter.UseVisualStyleBackColor = true;
        btnClearFilter.Click += btnClearFilter_Click;
        //
        // lblFilterInfo
        //
        lblFilterInfo.ForeColor = Color.DimGray;
        lblFilterInfo.Location = new Point(10, 124);
        lblFilterInfo.Name = "lblFilterInfo";
        lblFilterInfo.Size = new Size(240, 18);
        lblFilterInfo.TabIndex = 6;
        lblFilterInfo.Text = "Filtre yok — tüm kayıtlar gösteriliyor";
        //
        // grpLog
        //
        grpLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpLog.Controls.Add(lstLog);
        grpLog.Controls.Add(lblLegend);
        grpLog.Location = new Point(284, 76);
        grpLog.Name = "grpLog";
        grpLog.Padding = new Padding(8);
        grpLog.Size = new Size(470, 532);
        grpLog.TabIndex = 5;
        grpLog.TabStop = false;
        grpLog.Text = "Olay Kayıtları";
        //
        // lstLog
        //
        lstLog.Dock = DockStyle.Fill;
        lstLog.DrawMode = DrawMode.OwnerDrawFixed;
        lstLog.Font = new Font("Consolas", 9.75F);
        lstLog.IntegralHeight = false;
        lstLog.ItemHeight = 18;
        lstLog.Location = new Point(8, 24);
        lstLog.Name = "lstLog";
        lstLog.Size = new Size(454, 478);
        lstLog.TabIndex = 0;
        lstLog.TabStop = false;
        lstLog.DrawItem += lstLog_DrawItem;
        //
        // lblLegend
        //
        lblLegend.Dock = DockStyle.Bottom;
        lblLegend.ForeColor = Color.DimGray;
        lblLegend.Location = new Point(8, 502);
        lblLegend.Name = "lblLegend";
        lblLegend.Size = new Size(454, 22);
        lblLegend.TabIndex = 1;
        lblLegend.Text = "Renkler:  mavi = KeyDown   ·   gri = KeyUp   ·   yeşil = KeyPress";
        lblLegend.TextAlign = ContentAlignment.MiddleLeft;
        //
        // grpStats
        //
        grpStats.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        grpStats.Controls.Add(lblTotalKeys);
        grpStats.Controls.Add(lblTotalEvents);
        grpStats.Controls.Add(lblDuration);
        grpStats.Controls.Add(lblKeysPerMinute);
        grpStats.Controls.Add(lblTopKeys);
        grpStats.Controls.Add(lstTopKeys);
        grpStats.Location = new Point(766, 76);
        grpStats.Name = "grpStats";
        grpStats.Size = new Size(222, 532);
        grpStats.TabIndex = 6;
        grpStats.TabStop = false;
        grpStats.Text = "İstatistikler";
        //
        // lblTotalKeys
        //
        lblTotalKeys.AutoSize = true;
        lblTotalKeys.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTotalKeys.Location = new Point(10, 24);
        lblTotalKeys.Name = "lblTotalKeys";
        lblTotalKeys.Size = new Size(141, 19);
        lblTotalKeys.TabIndex = 0;
        lblTotalKeys.Text = "Toplam tuş basımı: 0";
        //
        // lblTotalEvents
        //
        lblTotalEvents.AutoSize = true;
        lblTotalEvents.Location = new Point(10, 50);
        lblTotalEvents.Name = "lblTotalEvents";
        lblTotalEvents.Size = new Size(84, 15);
        lblTotalEvents.TabIndex = 1;
        lblTotalEvents.Text = "Toplam olay: 0";
        //
        // lblDuration
        //
        lblDuration.AutoSize = true;
        lblDuration.Location = new Point(10, 72);
        lblDuration.Name = "lblDuration";
        lblDuration.Size = new Size(127, 15);
        lblDuration.TabIndex = 2;
        lblDuration.Text = "Kayıt süresi: 00:00:00";
        //
        // lblKeysPerMinute
        //
        lblKeysPerMinute.AutoSize = true;
        lblKeysPerMinute.Location = new Point(10, 94);
        lblKeysPerMinute.Name = "lblKeysPerMinute";
        lblKeysPerMinute.Size = new Size(111, 15);
        lblKeysPerMinute.TabIndex = 3;
        lblKeysPerMinute.Text = "Dakikadaki tuş: 0";
        //
        // lblTopKeys
        //
        lblTopKeys.AutoSize = true;
        lblTopKeys.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTopKeys.Location = new Point(10, 126);
        lblTopKeys.Name = "lblTopKeys";
        lblTopKeys.Size = new Size(160, 15);
        lblTopKeys.TabIndex = 4;
        lblTopKeys.Text = "En sık kullanılan 10 tuş:";
        //
        // lstTopKeys
        //
        lstTopKeys.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstTopKeys.BorderStyle = BorderStyle.None;
        lstTopKeys.DrawMode = DrawMode.OwnerDrawFixed;
        lstTopKeys.IntegralHeight = false;
        lstTopKeys.ItemHeight = 24;
        lstTopKeys.Location = new Point(10, 148);
        lstTopKeys.Name = "lstTopKeys";
        lstTopKeys.SelectionMode = SelectionMode.None;
        lstTopKeys.Size = new Size(202, 372);
        lstTopKeys.TabIndex = 5;
        lstTopKeys.TabStop = false;
        lstTopKeys.DrawItem += lstTopKeys_DrawItem;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblCount });
        statusStrip.Location = new Point(0, 618);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1000, 22);
        statusStrip.TabIndex = 7;
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(900, 17);
        lblStatus.Spring = true;
        lblStatus.Text = "Hazır. Kaydı başlatmak için \"Başlat\" butonuna basın.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblCount
        //
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(50, 17);
        lblCount.Text = "0 kayıt";
        //
        // uiTimer
        //
        uiTimer.Enabled = true;
        uiTimer.Interval = 500;
        uiTimer.Tick += uiTimer_Tick;
        //
        // saveFileDialog
        //
        saveFileDialog.DefaultExt = "txt";
        saveFileDialog.Filter = "Metin dosyası (*.txt)|*.txt";
        saveFileDialog.Title = "Kayıtları .txt dosyasına kaydet";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 640);
        Controls.Add(grpStats);
        Controls.Add(grpLog);
        Controls.Add(grpFilter);
        Controls.Add(grpEvents);
        Controls.Add(grpPassword);
        Controls.Add(grpPlayground);
        Controls.Add(statusStrip);
        Controls.Add(pnlToolbar);
        KeyPreview = true;
        MinimumSize = new Size(1016, 679);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Key Event Logger — Eğitsel Klavye Olay Kaydedici";
        Activated += MainForm_Activated;
        Deactivate += MainForm_Deactivate;
        FormClosing += MainForm_FormClosing;
        Shown += MainForm_Shown;
        KeyDown += MainForm_KeyDown;
        KeyPress += MainForm_KeyPress;
        KeyUp += MainForm_KeyUp;
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        grpPlayground.ResumeLayout(false);
        grpPlayground.PerformLayout();
        grpPassword.ResumeLayout(false);
        grpPassword.PerformLayout();
        grpEvents.ResumeLayout(false);
        grpEvents.PerformLayout();
        grpFilter.ResumeLayout(false);
        grpFilter.PerformLayout();
        grpLog.ResumeLayout(false);
        grpStats.ResumeLayout(false);
        grpStats.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlToolbar;
    private Button btnStart;
    private Button btnStop;
    private Button btnClear;
    private Button btnSave;
    private Panel pnlIndicator;
    private Label lblRecordingState;
    private Label lblFocusState;
    private GroupBox grpPlayground;
    private Label lblPlaygroundHint;
    private TextBox txtPlayground;
    private GroupBox grpPassword;
    private Label lblPasswordInfo;
    private TextBox txtPassword;
    private GroupBox grpEvents;
    private CheckBox chkKeyDown;
    private CheckBox chkKeyUp;
    private CheckBox chkKeyPress;
    private GroupBox grpFilter;
    private Label lblFrom;
    private DateTimePicker dtpFrom;
    private Label lblTo;
    private DateTimePicker dtpTo;
    private Button btnFilter;
    private Button btnClearFilter;
    private Label lblFilterInfo;
    private GroupBox grpLog;
    private ListBox lstLog;
    private Label lblLegend;
    private GroupBox grpStats;
    private Label lblTotalKeys;
    private Label lblTotalEvents;
    private Label lblDuration;
    private Label lblKeysPerMinute;
    private Label lblTopKeys;
    private ListBox lstTopKeys;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
    private ToolStripStatusLabel lblCount;
    private System.Windows.Forms.Timer uiTimer;
    private SaveFileDialog saveFileDialog;
}
