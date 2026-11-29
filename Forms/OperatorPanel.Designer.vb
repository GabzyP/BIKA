<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class OperatorPanel
    Inherits System.Windows.Forms.UserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        ' ── Deklarasi kontrol ─────────────────────────────────────────────────
        tabMain         = New System.Windows.Forms.TabControl()
        tabLaporan      = New System.Windows.Forms.TabPage()
        splitLaporan    = New System.Windows.Forms.SplitContainer()
        pnlFormLaporan  = New System.Windows.Forms.Panel()
        lblKlien        = New System.Windows.Forms.Label()
        tKlien          = New ReaLTaiizor.Controls.NightTextBox()
        lblKontak       = New System.Windows.Forms.Label()
        tKontak         = New ReaLTaiizor.Controls.NightTextBox()
        lblProp         = New System.Windows.Forms.Label()
        tProp           = New ReaLTaiizor.Controls.NightTextBox()
        lblAlamat       = New System.Windows.Forms.Label()
        tAlamat         = New ReaLTaiizor.Controls.NightTextBox()
        lblJenisProp    = New System.Windows.Forms.Label()
        cProp           = New System.Windows.Forms.ComboBox()
        lblEntitas      = New System.Windows.Forms.Label()
        cEnt            = New System.Windows.Forms.ComboBox()
        lblPanikTitle   = New System.Windows.Forms.Label()
        tbPanik         = New System.Windows.Forms.TrackBar()
        lblPanik        = New System.Windows.Forms.Label()
        lblGejalaTitle  = New System.Windows.Forms.Label()
        pnlGejala       = New System.Windows.Forms.FlowLayoutPanel()
        lblDesk         = New System.Windows.Forms.Label()
        tDesk           = New ReaLTaiizor.Controls.NightTextBox()
        btnSimpan       = New ReaLTaiizor.Controls.CyberButton()
        pnlPreview      = New System.Windows.Forms.Panel()
        lblPreviewTitle = New System.Windows.Forms.Label()
        preview         = New System.Windows.Forms.RichTextBox()
        tabMisi         = New System.Windows.Forms.TabPage()
        pnlMisi         = New System.Windows.Forms.Panel()
        pnlBarMisi      = New System.Windows.Forms.FlowLayoutPanel()
        cStatus         = New System.Windows.Forms.ComboBox()
        cTier           = New System.Windows.Forms.ComboBox()
        tCari           = New ReaLTaiizor.Controls.NightTextBox()
        lblDari         = New System.Windows.Forms.Label()
        dDari           = New System.Windows.Forms.DateTimePicker()
        lblSampai       = New System.Windows.Forms.Label()
        dSampai         = New System.Windows.Forms.DateTimePicker()
        chkAktif        = New System.Windows.Forms.CheckBox()
        pnlActionBar    = New System.Windows.Forms.FlowLayoutPanel()
        btnCari         = New ReaLTaiizor.Controls.CyberButton()
        btnTugaskan     = New ReaLTaiizor.Controls.CyberButton()
        btnBatalkan     = New ReaLTaiizor.Controls.CyberButton()
        gMisi           = New System.Windows.Forms.DataGridView()

        tabMain.SuspendLayout()
        tabLaporan.SuspendLayout()
        CType(splitLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
        splitLaporan.Panel1.SuspendLayout()
        splitLaporan.Panel2.SuspendLayout()
        splitLaporan.SuspendLayout()
        pnlFormLaporan.SuspendLayout()
        CType(tbPanik, System.ComponentModel.ISupportInitialize).BeginInit()
        pnlPreview.SuspendLayout()
        tabMisi.SuspendLayout()
        pnlMisi.SuspendLayout()
        pnlBarMisi.SuspendLayout()
        pnlActionBar.SuspendLayout()
        CType(gMisi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' ── tabMain ───────────────────────────────────────────────────────────
        tabMain.Controls.Add(tabLaporan)
        tabMain.Controls.Add(tabMisi)
        tabMain.Dock         = System.Windows.Forms.DockStyle.Fill
        tabMain.DrawMode     = System.Windows.Forms.TabDrawMode.OwnerDrawFixed
        tabMain.Font         = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        tabMain.ItemSize     = New System.Drawing.Size(220, 34)
        tabMain.Location     = New System.Drawing.Point(0, 0)
        tabMain.Name         = "tabMain"
        tabMain.Padding      = New System.Drawing.Point(16, 6)
        tabMain.SelectedIndex = 0
        tabMain.Size         = New System.Drawing.Size(900, 540)
        tabMain.TabIndex     = 0

        ' ── tabLaporan ────────────────────────────────────────────────────────
        tabLaporan.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        tabLaporan.Controls.Add(splitLaporan)
        tabLaporan.Location  = New System.Drawing.Point(4, 38)
        tabLaporan.Name      = "tabLaporan"
        tabLaporan.Size      = New System.Drawing.Size(892, 498)
        tabLaporan.TabIndex  = 0
        tabLaporan.Text      = "Laporan Baru"

        ' ── splitLaporan ──────────────────────────────────────────────────────
        splitLaporan.Dock              = System.Windows.Forms.DockStyle.Fill
        splitLaporan.BackColor         = System.Drawing.Color.FromArgb(32, 43, 56)
        splitLaporan.Location          = New System.Drawing.Point(0, 0)
        splitLaporan.Name              = "splitLaporan"
        splitLaporan.Panel1.Controls.Add(pnlFormLaporan)
        splitLaporan.Panel2.Controls.Add(pnlPreview)
        splitLaporan.Size              = New System.Drawing.Size(892, 498)
        splitLaporan.SplitterDistance  = 530
        splitLaporan.SplitterWidth     = 4
        splitLaporan.TabIndex          = 0

        ' ── pnlFormLaporan ────────────────────────────────────────────────────
        pnlFormLaporan.AutoScroll  = True
        pnlFormLaporan.BackColor   = System.Drawing.Color.FromArgb(15, 20, 26)
        pnlFormLaporan.Dock        = System.Windows.Forms.DockStyle.Fill
        pnlFormLaporan.Location    = New System.Drawing.Point(0, 0)
        pnlFormLaporan.Name        = "pnlFormLaporan"
        pnlFormLaporan.Padding     = New System.Windows.Forms.Padding(20, 16, 20, 16)
        pnlFormLaporan.Size        = New System.Drawing.Size(530, 498)
        pnlFormLaporan.TabIndex    = 0

        ' Tambahkan kontrol ke pnlFormLaporan (urutan terbalik = tampil atas dulu)
        pnlFormLaporan.Controls.Add(btnSimpan)
        pnlFormLaporan.Controls.Add(tDesk)
        pnlFormLaporan.Controls.Add(lblDesk)
        pnlFormLaporan.Controls.Add(pnlGejala)
        pnlFormLaporan.Controls.Add(lblGejalaTitle)
        pnlFormLaporan.Controls.Add(lblPanik)
        pnlFormLaporan.Controls.Add(tbPanik)
        pnlFormLaporan.Controls.Add(lblPanikTitle)
        pnlFormLaporan.Controls.Add(cEnt)
        pnlFormLaporan.Controls.Add(lblEntitas)
        pnlFormLaporan.Controls.Add(cProp)
        pnlFormLaporan.Controls.Add(lblJenisProp)
        pnlFormLaporan.Controls.Add(tAlamat)
        pnlFormLaporan.Controls.Add(lblAlamat)
        pnlFormLaporan.Controls.Add(tProp)
        pnlFormLaporan.Controls.Add(lblProp)
        pnlFormLaporan.Controls.Add(tKontak)
        pnlFormLaporan.Controls.Add(lblKontak)
        pnlFormLaporan.Controls.Add(tKlien)
        pnlFormLaporan.Controls.Add(lblKlien)

        ' ── label & field helpers (Anchor=TopLeftRight, Width via Anchor) ─────
        Dim cW = 490   ' lebar kontrol input (akan stretch via Anchor)
        Dim baseX = 20

        ' lblKlien
        lblKlien.AutoSize  = True
        lblKlien.Font      = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        lblKlien.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        lblKlien.Location  = New System.Drawing.Point(baseX, 16)
        lblKlien.Name      = "lblKlien"
        lblKlien.Text      = "NAMA KLIEN"

        ' tKlien
        tKlien.ActiveBorderColor   = System.Drawing.Color.FromArgb(20, 184, 166)
        tKlien.Anchor              = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        tKlien.BackColor           = System.Drawing.Color.FromArgb(32, 43, 56)
        tKlien.BaseBackColor       = System.Drawing.Color.FromArgb(32, 43, 56)
        tKlien.ColorBordersOnEnter = True
        tKlien.DisableBorderColor  = System.Drawing.Color.FromArgb(48, 63, 80)
        tKlien.Font                = New System.Drawing.Font("Segoe UI", 10.0!)
        tKlien.ForeColor           = System.Drawing.Color.FromArgb(241, 245, 249)
        tKlien.Image               = Nothing
        tKlien.Location            = New System.Drawing.Point(baseX, 36)
        tKlien.MaxLength           = 32767
        tKlien.Multiline           = False
        tKlien.Name                = "tKlien"
        tKlien.Size                = New System.Drawing.Size(cW, 42)
        tKlien.TabIndex            = 0
        tKlien.TextAlignment       = System.Windows.Forms.HorizontalAlignment.Left
        tKlien.Watermark           = "Nama klien / pelapor"
        tKlien.WatermarkColor      = System.Drawing.Color.FromArgb(100, 116, 139)

        ' lblKontak
        lblKontak.AutoSize  = True
        lblKontak.Font      = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        lblKontak.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        lblKontak.Location  = New System.Drawing.Point(baseX, 86)
        lblKontak.Name      = "lblKontak"
        lblKontak.Text      = "KONTAK (TELEPON / EMAIL)"

        ' tKontak
        tKontak.ActiveBorderColor   = System.Drawing.Color.FromArgb(20, 184, 166)
        tKontak.Anchor              = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        tKontak.BackColor           = System.Drawing.Color.FromArgb(32, 43, 56)
        tKontak.BaseBackColor       = System.Drawing.Color.FromArgb(32, 43, 56)
        tKontak.ColorBordersOnEnter = True
        tKontak.DisableBorderColor  = System.Drawing.Color.FromArgb(48, 63, 80)
        tKontak.Font                = New System.Drawing.Font("Segoe UI", 10.0!)
        tKontak.ForeColor           = System.Drawing.Color.FromArgb(241, 245, 249)
        tKontak.Image               = Nothing
        tKontak.Location            = New System.Drawing.Point(baseX, 106)
        tKontak.MaxLength           = 32767
        tKontak.Multiline           = False
        tKontak.Name                = "tKontak"
        tKontak.Size                = New System.Drawing.Size(cW, 42)
        tKontak.TabIndex            = 1
        tKontak.TextAlignment       = System.Windows.Forms.HorizontalAlignment.Left
        tKontak.Watermark           = "Nomor telepon atau email klien"
        tKontak.WatermarkColor      = System.Drawing.Color.FromArgb(100, 116, 139)

        ' lblProp
        lblProp.AutoSize  = True
        lblProp.Font      = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        lblProp.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        lblProp.Location  = New System.Drawing.Point(baseX, 156)
        lblProp.Name      = "lblProp"
        lblProp.Text      = "NAMA PROPERTI"

        ' tProp
        tProp.ActiveBorderColor   = System.Drawing.Color.FromArgb(20, 184, 166)
        tProp.Anchor              = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        tProp.BackColor           = System.Drawing.Color.FromArgb(32, 43, 56)
        tProp.BaseBackColor       = System.Drawing.Color.FromArgb(32, 43, 56)
        tProp.ColorBordersOnEnter = True
        tProp.DisableBorderColor  = System.Drawing.Color.FromArgb(48, 63, 80)
        tProp.Font                = New System.Drawing.Font("Segoe UI", 10.0!)
        tProp.ForeColor           = System.Drawing.Color.FromArgb(241, 245, 249)
        tProp.Image               = Nothing
        tProp.Location            = New System.Drawing.Point(baseX, 176)
        tProp.MaxLength           = 32767
        tProp.Multiline           = False
        tProp.Name                = "tProp"
        tProp.Size                = New System.Drawing.Size(cW, 42)
        tProp.TabIndex            = 2
        tProp.TextAlignment       = System.Windows.Forms.HorizontalAlignment.Left
        tProp.Watermark           = "Nama properti (mis. Rumah Pak Budi)"
        tProp.WatermarkColor      = System.Drawing.Color.FromArgb(100, 116, 139)

        ' lblAlamat
        lblAlamat.AutoSize  = True
        lblAlamat.Font      = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        lblAlamat.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        lblAlamat.Location  = New System.Drawing.Point(baseX, 226)
        lblAlamat.Name      = "lblAlamat"
        lblAlamat.Text      = "ALAMAT PROPERTI"

        ' tAlamat
        tAlamat.ActiveBorderColor   = System.Drawing.Color.FromArgb(20, 184, 166)
        tAlamat.Anchor              = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        tAlamat.BackColor           = System.Drawing.Color.FromArgb(32, 43, 56)
        tAlamat.BaseBackColor       = System.Drawing.Color.FromArgb(32, 43, 56)
        tAlamat.ColorBordersOnEnter = True
        tAlamat.DisableBorderColor  = System.Drawing.Color.FromArgb(48, 63, 80)
        tAlamat.Font                = New System.Drawing.Font("Segoe UI", 10.0!)
        tAlamat.ForeColor           = System.Drawing.Color.FromArgb(241, 245, 249)
        tAlamat.Image               = Nothing
        tAlamat.Location            = New System.Drawing.Point(baseX, 246)
        tAlamat.MaxLength           = 32767
        tAlamat.Multiline           = False
        tAlamat.Name                = "tAlamat"
        tAlamat.Size                = New System.Drawing.Size(cW, 42)
        tAlamat.TabIndex            = 3
        tAlamat.TextAlignment       = System.Windows.Forms.HorizontalAlignment.Left
        tAlamat.Watermark           = "Jl. ... No. ..."
        tAlamat.WatermarkColor      = System.Drawing.Color.FromArgb(100, 116, 139)

        ' lblJenisProp
        lblJenisProp.AutoSize  = True
        lblJenisProp.Font      = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        lblJenisProp.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        lblJenisProp.Location  = New System.Drawing.Point(baseX, 296)
        lblJenisProp.Name      = "lblJenisProp"
        lblJenisProp.Text      = "JENIS PROPERTI"

        ' cProp
        cProp.Anchor        = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        cProp.BackColor     = System.Drawing.Color.FromArgb(32, 43, 56)
        cProp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        cProp.FlatStyle     = System.Windows.Forms.FlatStyle.Flat
        cProp.Font          = New System.Drawing.Font("Segoe UI", 10.0!)
        cProp.ForeColor     = System.Drawing.Color.FromArgb(241, 245, 249)
        cProp.Location      = New System.Drawing.Point(baseX, 316)
        cProp.Name          = "cProp"
        cProp.Size          = New System.Drawing.Size(cW, 32)
        cProp.TabIndex      = 4

        ' lblEntitas
        lblEntitas.AutoSize  = True
        lblEntitas.Font      = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        lblEntitas.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        lblEntitas.Location  = New System.Drawing.Point(baseX, 356)
        lblEntitas.Name      = "lblEntitas"
        lblEntitas.Text      = "DUGAAN ENTITAS"

        ' cEnt
        cEnt.Anchor        = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        cEnt.BackColor     = System.Drawing.Color.FromArgb(32, 43, 56)
        cEnt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        cEnt.FlatStyle     = System.Windows.Forms.FlatStyle.Flat
        cEnt.Font          = New System.Drawing.Font("Segoe UI", 10.0!)
        cEnt.ForeColor     = System.Drawing.Color.FromArgb(241, 245, 249)
        cEnt.Location      = New System.Drawing.Point(baseX, 376)
        cEnt.Name          = "cEnt"
        cEnt.Size          = New System.Drawing.Size(cW, 32)
        cEnt.TabIndex      = 5

        ' lblPanikTitle
        lblPanikTitle.AutoSize  = True
        lblPanikTitle.Font      = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        lblPanikTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        lblPanikTitle.Location  = New System.Drawing.Point(baseX, 416)
        lblPanikTitle.Name      = "lblPanikTitle"
        lblPanikTitle.Text      = "TINGKAT KEPANIKAN KLIEN"

        ' tbPanik
        tbPanik.Anchor    = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        tbPanik.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        tbPanik.Location  = New System.Drawing.Point(baseX, 436)
        tbPanik.Maximum   = 10
        tbPanik.Minimum   = 1
        tbPanik.Name      = "tbPanik"
        tbPanik.Size      = New System.Drawing.Size(400, 42)
        tbPanik.TabIndex  = 6
        tbPanik.Value     = 5

        ' lblPanik
        lblPanik.AutoSize  = True
        lblPanik.Font      = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        lblPanik.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11)
        lblPanik.Location  = New System.Drawing.Point(430, 440)
        lblPanik.Name      = "lblPanik"
        lblPanik.Text      = "5 / 10"

        ' lblGejalaTitle
        lblGejalaTitle.AutoSize  = True
        lblGejalaTitle.Font      = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        lblGejalaTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        lblGejalaTitle.Location  = New System.Drawing.Point(baseX, 486)
        lblGejalaTitle.Name      = "lblGejalaTitle"
        lblGejalaTitle.Text      = "GEJALA GANGGUAN (pilih semua yang sesuai)"

        ' pnlGejala
        pnlGejala.Anchor        = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        pnlGejala.AutoSize      = True
        pnlGejala.AutoSizeMode  = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        pnlGejala.BackColor     = System.Drawing.Color.FromArgb(15, 20, 26)
        pnlGejala.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        pnlGejala.Location      = New System.Drawing.Point(baseX, 506)
        pnlGejala.Name          = "pnlGejala"
        pnlGejala.Size          = New System.Drawing.Size(cW, 100)
        pnlGejala.TabIndex      = 7
        pnlGejala.WrapContents  = False

        ' lblDesk
        lblDesk.AutoSize  = True
        lblDesk.Font      = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        lblDesk.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        lblDesk.Location  = New System.Drawing.Point(baseX, 616)
        lblDesk.Name      = "lblDesk"
        lblDesk.Text      = "DESKRIPSI SINGKAT"

        ' tDesk
        tDesk.ActiveBorderColor   = System.Drawing.Color.FromArgb(20, 184, 166)
        tDesk.Anchor              = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        tDesk.BackColor           = System.Drawing.Color.FromArgb(32, 43, 56)
        tDesk.BaseBackColor       = System.Drawing.Color.FromArgb(32, 43, 56)
        tDesk.ColorBordersOnEnter = True
        tDesk.DisableBorderColor  = System.Drawing.Color.FromArgb(48, 63, 80)
        tDesk.Font                = New System.Drawing.Font("Segoe UI", 10.0!)
        tDesk.ForeColor           = System.Drawing.Color.FromArgb(241, 245, 249)
        tDesk.Image               = Nothing
        tDesk.Location            = New System.Drawing.Point(baseX, 636)
        tDesk.MaxLength           = 32767
        tDesk.Multiline           = True
        tDesk.Name                = "tDesk"
        tDesk.Size                = New System.Drawing.Size(cW, 80)
        tDesk.TabIndex            = 8
        tDesk.TextAlignment       = System.Windows.Forms.HorizontalAlignment.Left
        tDesk.Watermark           = "Deskripsi singkat kejadian..."
        tDesk.WatermarkColor      = System.Drawing.Color.FromArgb(100, 116, 139)

        ' btnSimpan
        btnSimpan.Alpha                     = 255
        btnSimpan.Anchor                    = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        btnSimpan.BackColor                 = System.Drawing.Color.Transparent
        btnSimpan.Background                = True
        btnSimpan.Background_WidthPen       = 1.0!
        btnSimpan.BackgroundPen             = False
        btnSimpan.ColorBackground           = System.Drawing.Color.FromArgb(20, 184, 166)
        btnSimpan.ColorBackground_1         = System.Drawing.Color.FromArgb(20, 184, 166)
        btnSimpan.ColorBackground_2         = System.Drawing.Color.FromArgb(13, 148, 136)
        btnSimpan.ColorBackground_Pen       = System.Drawing.Color.FromArgb(48, 63, 80)
        btnSimpan.ColorLighting             = System.Drawing.Color.FromArgb(20, 184, 166)
        btnSimpan.ColorPen_1                = System.Drawing.Color.FromArgb(20, 184, 166)
        btnSimpan.ColorPen_2                = System.Drawing.Color.FromArgb(13, 148, 136)
        btnSimpan.Cursor                    = System.Windows.Forms.Cursors.Hand
        btnSimpan.CyberButtonStyle          = ReaLTaiizor.Enum.Cyber.StateStyle.Custom
        btnSimpan.Effect_1                  = False
        btnSimpan.Effect_2                  = False
        btnSimpan.Font                      = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        btnSimpan.ForeColor                 = System.Drawing.Color.FromArgb(15, 20, 26)
        btnSimpan.Lighting                  = False
        btnSimpan.LinearGradient_Background = False
        btnSimpan.LinearGradientPen         = False
        btnSimpan.Location                  = New System.Drawing.Point(baseX, 730)
        btnSimpan.Name                      = "btnSimpan"
        btnSimpan.PenWidth                  = 2
        btnSimpan.Rounding                  = True
        btnSimpan.RoundingInt               = 8
        btnSimpan.Size                      = New System.Drawing.Size(cW, 50)
        btnSimpan.SmoothingMode             = System.Drawing.Drawing2D.SmoothingMode.HighQuality
        btnSimpan.TabIndex                  = 9
        btnSimpan.TextButton                = "SIMPAN LAPORAN BARU"
        btnSimpan.TextRenderingHint         = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        btnSimpan.Timer_Effect_1            = 5
        btnSimpan.Timer_RGB                 = 300

        ' ── pnlPreview ────────────────────────────────────────────────────────
        pnlPreview.BackColor   = System.Drawing.Color.FromArgb(24, 32, 42)
        pnlPreview.Controls.Add(preview)
        pnlPreview.Controls.Add(lblPreviewTitle)
        pnlPreview.Dock        = System.Windows.Forms.DockStyle.Fill
        pnlPreview.Location    = New System.Drawing.Point(0, 0)
        pnlPreview.Name        = "pnlPreview"
        pnlPreview.Padding     = New System.Windows.Forms.Padding(16, 18, 16, 18)
        pnlPreview.Size        = New System.Drawing.Size(358, 498)
        pnlPreview.TabIndex    = 0

        ' lblPreviewTitle
        lblPreviewTitle.Dock      = System.Windows.Forms.DockStyle.Top
        lblPreviewTitle.Font      = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        lblPreviewTitle.ForeColor = System.Drawing.Color.FromArgb(20, 184, 166)
        lblPreviewTitle.Location  = New System.Drawing.Point(16, 18)
        lblPreviewTitle.Name      = "lblPreviewTitle"
        lblPreviewTitle.Size      = New System.Drawing.Size(326, 30)
        lblPreviewTitle.TabIndex  = 0
        lblPreviewTitle.Text      = "ESTIMASI ANALISIS REAL-TIME"

        ' preview (RichTextBox — lebih baik dari Label untuk teks panjang)
        preview.BackColor   = System.Drawing.Color.FromArgb(24, 32, 42)
        preview.BorderStyle = System.Windows.Forms.BorderStyle.None
        preview.Dock        = System.Windows.Forms.DockStyle.Fill
        preview.Font        = New System.Drawing.Font("Consolas", 9.5!)
        preview.ForeColor   = System.Drawing.Color.FromArgb(241, 245, 249)
        preview.Location    = New System.Drawing.Point(16, 48)
        preview.Name        = "preview"
        preview.ReadOnly    = True
        preview.ScrollBars  = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        preview.Size        = New System.Drawing.Size(326, 432)
        preview.TabIndex    = 1
        preview.Text        = "Pilih jenis properti dan entitas" & vbCrLf & "untuk melihat estimasi analisis..."

        ' ── tabMisi ───────────────────────────────────────────────────────────
        tabMisi.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        tabMisi.Controls.Add(pnlMisi)
        tabMisi.Location  = New System.Drawing.Point(4, 38)
        tabMisi.Name      = "tabMisi"
        tabMisi.Size      = New System.Drawing.Size(892, 498)
        tabMisi.TabIndex  = 1
        tabMisi.Text      = "Daftar Misi & Penugasan"

        ' ── pnlMisi ───────────────────────────────────────────────────────────
        pnlMisi.Controls.Add(gMisi)
        pnlMisi.Controls.Add(pnlActionBar)
        pnlMisi.Controls.Add(pnlBarMisi)
        pnlMisi.Dock      = System.Windows.Forms.DockStyle.Fill
        pnlMisi.Location  = New System.Drawing.Point(0, 0)
        pnlMisi.Name      = "pnlMisi"
        pnlMisi.Padding   = New System.Windows.Forms.Padding(10, 10, 10, 10)
        pnlMisi.Size      = New System.Drawing.Size(892, 498)
        pnlMisi.TabIndex  = 0

        ' ── pnlBarMisi (filter bar) ───────────────────────────────────────────
        pnlBarMisi.AutoSize      = True
        pnlBarMisi.BackColor     = System.Drawing.Color.FromArgb(24, 32, 42)
        pnlBarMisi.Dock          = System.Windows.Forms.DockStyle.Top
        pnlBarMisi.Location      = New System.Drawing.Point(10, 10)
        pnlBarMisi.Name          = "pnlBarMisi"
        pnlBarMisi.Padding       = New System.Windows.Forms.Padding(6, 8, 6, 8)
        pnlBarMisi.Size          = New System.Drawing.Size(872, 54)
        pnlBarMisi.TabIndex      = 1
        pnlBarMisi.WrapContents  = False

        ' cStatus
        cStatus.BackColor     = System.Drawing.Color.FromArgb(32, 43, 56)
        cStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        cStatus.FlatStyle     = System.Windows.Forms.FlatStyle.Flat
        cStatus.Font          = New System.Drawing.Font("Segoe UI", 9.5!)
        cStatus.ForeColor     = System.Drawing.Color.FromArgb(241, 245, 249)
        cStatus.Margin        = New System.Windows.Forms.Padding(0, 5, 10, 5)
        cStatus.Name          = "cStatus"
        cStatus.Size          = New System.Drawing.Size(140, 29)
        cStatus.TabIndex      = 0

        ' cTier
        cTier.BackColor     = System.Drawing.Color.FromArgb(32, 43, 56)
        cTier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        cTier.FlatStyle     = System.Windows.Forms.FlatStyle.Flat
        cTier.Font          = New System.Drawing.Font("Segoe UI", 9.5!)
        cTier.ForeColor     = System.Drawing.Color.FromArgb(241, 245, 249)
        cTier.Margin        = New System.Windows.Forms.Padding(0, 5, 10, 5)
        cTier.Name          = "cTier"
        cTier.Size          = New System.Drawing.Size(80, 29)
        cTier.TabIndex      = 1

        ' tCari
        tCari.ActiveBorderColor   = System.Drawing.Color.FromArgb(20, 184, 166)
        tCari.BackColor           = System.Drawing.Color.FromArgb(32, 43, 56)
        tCari.BaseBackColor       = System.Drawing.Color.FromArgb(32, 43, 56)
        tCari.ColorBordersOnEnter = True
        tCari.DisableBorderColor  = System.Drawing.Color.FromArgb(48, 63, 80)
        tCari.Font                = New System.Drawing.Font("Segoe UI", 9.5!)
        tCari.ForeColor           = System.Drawing.Color.FromArgb(241, 245, 249)
        tCari.Image               = Nothing
        tCari.Margin              = New System.Windows.Forms.Padding(0, 1, 10, 1)
        tCari.MaxLength           = 32767
        tCari.Multiline           = False
        tCari.Name                = "tCari"
        tCari.Size                = New System.Drawing.Size(220, 48)
        tCari.TabIndex            = 2
        tCari.TextAlignment       = System.Windows.Forms.HorizontalAlignment.Left
        tCari.Watermark           = "Cari klien / properti / nomor"
        tCari.WatermarkColor      = System.Drawing.Color.FromArgb(100, 116, 139)

        ' lblDari
        lblDari.AutoSize  = True
        lblDari.Font      = New System.Drawing.Font("Segoe UI", 9.0!)
        lblDari.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        lblDari.Margin    = New System.Windows.Forms.Padding(4, 13, 4, 0)
        lblDari.Name      = "lblDari"
        lblDari.Text      = "Dari:"

        ' dDari
        dDari.Checked   = False
        dDari.Font      = New System.Drawing.Font("Segoe UI", 9.5!)
        dDari.Format    = System.Windows.Forms.DateTimePickerFormat.Short
        dDari.Margin    = New System.Windows.Forms.Padding(0, 5, 10, 5)
        dDari.Name      = "dDari"
        dDari.ShowCheckBox = True
        dDari.Size      = New System.Drawing.Size(140, 29)
        dDari.TabIndex  = 3

        ' lblSampai
        lblSampai.AutoSize  = True
        lblSampai.Font      = New System.Drawing.Font("Segoe UI", 9.0!)
        lblSampai.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        lblSampai.Margin    = New System.Windows.Forms.Padding(4, 13, 4, 0)
        lblSampai.Name      = "lblSampai"
        lblSampai.Text      = "s/d:"

        ' dSampai
        dSampai.Checked   = False
        dSampai.Font      = New System.Drawing.Font("Segoe UI", 9.5!)
        dSampai.Format    = System.Windows.Forms.DateTimePickerFormat.Short
        dSampai.Margin    = New System.Windows.Forms.Padding(0, 5, 10, 5)
        dSampai.Name      = "dSampai"
        dSampai.ShowCheckBox = True
        dSampai.Size      = New System.Drawing.Size(140, 29)
        dSampai.TabIndex  = 4

        ' chkAktif
        chkAktif.AutoSize   = True
        chkAktif.Checked    = True
        chkAktif.CheckState = System.Windows.Forms.CheckState.Checked
        chkAktif.Font       = New System.Drawing.Font("Segoe UI", 9.0!)
        chkAktif.ForeColor  = System.Drawing.Color.FromArgb(148, 163, 184)
        chkAktif.Margin     = New System.Windows.Forms.Padding(0, 12, 0, 0)
        chkAktif.Name       = "chkAktif"
        chkAktif.Size       = New System.Drawing.Size(140, 24)
        chkAktif.TabIndex   = 5
        chkAktif.Text       = "Belum selesai saja"

        pnlBarMisi.Controls.Add(cStatus)
        pnlBarMisi.Controls.Add(cTier)
        pnlBarMisi.Controls.Add(tCari)
        pnlBarMisi.Controls.Add(lblDari)
        pnlBarMisi.Controls.Add(dDari)
        pnlBarMisi.Controls.Add(lblSampai)
        pnlBarMisi.Controls.Add(dSampai)
        pnlBarMisi.Controls.Add(chkAktif)

        ' ── pnlActionBar (tombol aksi di bawah filter) ────────────────────────
        pnlActionBar.AutoSize     = True
        pnlActionBar.BackColor    = System.Drawing.Color.FromArgb(32, 43, 56)
        pnlActionBar.Dock         = System.Windows.Forms.DockStyle.Top
        pnlActionBar.Location     = New System.Drawing.Point(10, 64)
        pnlActionBar.Name         = "pnlActionBar"
        pnlActionBar.Padding      = New System.Windows.Forms.Padding(6, 6, 6, 6)
        pnlActionBar.Size         = New System.Drawing.Size(872, 58)
        pnlActionBar.TabIndex     = 2
        pnlActionBar.WrapContents = False

        ' btnCari
        btnCari.Alpha                     = 255
        btnCari.BackColor                 = System.Drawing.Color.Transparent
        btnCari.Background                = True
        btnCari.Background_WidthPen       = 1.0!
        btnCari.BackgroundPen             = True
        btnCari.ColorBackground           = System.Drawing.Color.FromArgb(32, 43, 56)
        btnCari.ColorBackground_1         = System.Drawing.Color.FromArgb(32, 43, 56)
        btnCari.ColorBackground_2         = System.Drawing.Color.FromArgb(32, 43, 56)
        btnCari.ColorBackground_Pen       = System.Drawing.Color.FromArgb(48, 63, 80)
        btnCari.ColorLighting             = System.Drawing.Color.FromArgb(48, 63, 80)
        btnCari.ColorPen_1                = System.Drawing.Color.FromArgb(48, 63, 80)
        btnCari.ColorPen_2                = System.Drawing.Color.FromArgb(48, 63, 80)
        btnCari.Cursor                    = System.Windows.Forms.Cursors.Hand
        btnCari.CyberButtonStyle          = ReaLTaiizor.Enum.Cyber.StateStyle.Custom
        btnCari.Effect_1                  = False
        btnCari.Effect_2                  = False
        btnCari.Font                      = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        btnCari.ForeColor                 = System.Drawing.Color.FromArgb(148, 163, 184)
        btnCari.Lighting                  = False
        btnCari.LinearGradient_Background = False
        btnCari.LinearGradientPen         = False
        btnCari.Margin                    = New System.Windows.Forms.Padding(0, 4, 10, 4)
        btnCari.Name                      = "btnCari"
        btnCari.PenWidth                  = 1
        btnCari.Rounding                  = True
        btnCari.RoundingInt               = 6
        btnCari.Size                      = New System.Drawing.Size(110, 42)
        btnCari.SmoothingMode             = System.Drawing.Drawing2D.SmoothingMode.HighQuality
        btnCari.TabIndex                  = 0
        btnCari.TextButton                = "CARI"
        btnCari.TextRenderingHint         = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        btnCari.Timer_Effect_1            = 5
        btnCari.Timer_RGB                 = 300

        ' btnTugaskan
        btnTugaskan.Alpha                     = 255
        btnTugaskan.BackColor                 = System.Drawing.Color.Transparent
        btnTugaskan.Background                = True
        btnTugaskan.Background_WidthPen       = 1.0!
        btnTugaskan.BackgroundPen             = False
        btnTugaskan.ColorBackground           = System.Drawing.Color.FromArgb(20, 184, 166)
        btnTugaskan.ColorBackground_1         = System.Drawing.Color.FromArgb(20, 184, 166)
        btnTugaskan.ColorBackground_2         = System.Drawing.Color.FromArgb(13, 148, 136)
        btnTugaskan.ColorBackground_Pen       = System.Drawing.Color.FromArgb(48, 63, 80)
        btnTugaskan.ColorLighting             = System.Drawing.Color.FromArgb(20, 184, 166)
        btnTugaskan.ColorPen_1                = System.Drawing.Color.FromArgb(20, 184, 166)
        btnTugaskan.ColorPen_2                = System.Drawing.Color.FromArgb(13, 148, 136)
        btnTugaskan.Cursor                    = System.Windows.Forms.Cursors.Hand
        btnTugaskan.CyberButtonStyle          = ReaLTaiizor.Enum.Cyber.StateStyle.Custom
        btnTugaskan.Effect_1                  = False
        btnTugaskan.Effect_2                  = False
        btnTugaskan.Font                      = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        btnTugaskan.ForeColor                 = System.Drawing.Color.FromArgb(15, 20, 26)
        btnTugaskan.Lighting                  = False
        btnTugaskan.LinearGradient_Background = False
        btnTugaskan.LinearGradientPen         = False
        btnTugaskan.Margin                    = New System.Windows.Forms.Padding(0, 4, 10, 4)
        btnTugaskan.Name                      = "btnTugaskan"
        btnTugaskan.PenWidth                  = 1
        btnTugaskan.Rounding                  = True
        btnTugaskan.RoundingInt               = 6
        btnTugaskan.Size                      = New System.Drawing.Size(220, 42)
        btnTugaskan.SmoothingMode             = System.Drawing.Drawing2D.SmoothingMode.HighQuality
        btnTugaskan.TabIndex                  = 1
        btnTugaskan.TextButton                = "TUGASKAN / TUGASKAN ULANG"
        btnTugaskan.TextRenderingHint         = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        btnTugaskan.Timer_Effect_1            = 5
        btnTugaskan.Timer_RGB                 = 300

        ' btnBatalkan
        btnBatalkan.Alpha                     = 255
        btnBatalkan.BackColor                 = System.Drawing.Color.Transparent
        btnBatalkan.Background                = True
        btnBatalkan.Background_WidthPen       = 1.0!
        btnBatalkan.BackgroundPen             = True
        btnBatalkan.ColorBackground           = System.Drawing.Color.FromArgb(32, 43, 56)
        btnBatalkan.ColorBackground_1         = System.Drawing.Color.FromArgb(32, 43, 56)
        btnBatalkan.ColorBackground_2         = System.Drawing.Color.FromArgb(32, 43, 56)
        btnBatalkan.ColorBackground_Pen       = System.Drawing.Color.FromArgb(48, 63, 80)
        btnBatalkan.ColorLighting             = System.Drawing.Color.FromArgb(185, 28, 28)
        btnBatalkan.ColorPen_1                = System.Drawing.Color.FromArgb(185, 28, 28)
        btnBatalkan.ColorPen_2                = System.Drawing.Color.FromArgb(185, 28, 28)
        btnBatalkan.Cursor                    = System.Windows.Forms.Cursors.Hand
        btnBatalkan.CyberButtonStyle          = ReaLTaiizor.Enum.Cyber.StateStyle.Custom
        btnBatalkan.Effect_1                  = False
        btnBatalkan.Effect_2                  = False
        btnBatalkan.Font                      = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        btnBatalkan.ForeColor                 = System.Drawing.Color.FromArgb(241, 245, 249)
        btnBatalkan.Lighting                  = False
        btnBatalkan.LinearGradient_Background = False
        btnBatalkan.LinearGradientPen         = False
        btnBatalkan.Margin                    = New System.Windows.Forms.Padding(0, 4, 10, 4)
        btnBatalkan.Name                      = "btnBatalkan"
        btnBatalkan.PenWidth                  = 1
        btnBatalkan.Rounding                  = True
        btnBatalkan.RoundingInt               = 6
        btnBatalkan.Size                      = New System.Drawing.Size(160, 42)
        btnBatalkan.SmoothingMode             = System.Drawing.Drawing2D.SmoothingMode.HighQuality
        btnBatalkan.TabIndex                  = 2
        btnBatalkan.TextButton                = "BATALKAN (ADMIN)"
        btnBatalkan.TextRenderingHint         = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        btnBatalkan.Timer_Effect_1            = 5
        btnBatalkan.Timer_RGB                 = 300

        pnlActionBar.Controls.Add(btnCari)
        pnlActionBar.Controls.Add(btnTugaskan)
        pnlActionBar.Controls.Add(btnBatalkan)

        ' ── gMisi ─────────────────────────────────────────────────────────────
        gMisi.AllowUserToAddRows      = False
        gMisi.AllowUserToDeleteRows   = False
        gMisi.BackgroundColor         = System.Drawing.Color.FromArgb(24, 32, 42)
        gMisi.BorderStyle             = System.Windows.Forms.BorderStyle.None
        gMisi.ColumnHeadersHeight     = 36
        gMisi.Dock                    = System.Windows.Forms.DockStyle.Fill
        gMisi.EnableHeadersVisualStyles = False
        gMisi.Location                = New System.Drawing.Point(10, 122)
        gMisi.MultiSelect             = False
        gMisi.Name                    = "gMisi"
        gMisi.ReadOnly                = True
        gMisi.RowHeadersVisible       = False
        gMisi.RowHeadersWidth         = 51
        gMisi.SelectionMode           = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        gMisi.Size                    = New System.Drawing.Size(872, 366)
        gMisi.TabIndex                = 0

        ' ── OperatorPanel ─────────────────────────────────────────────────────
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor           = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.Controls.Add(tabMain)
        Me.Name                = "OperatorPanel"
        Me.Size                = New System.Drawing.Size(900, 540)

        ' ── Resume ────────────────────────────────────────────────────────────
        tabMain.ResumeLayout(False)
        tabLaporan.ResumeLayout(False)
        splitLaporan.Panel1.ResumeLayout(False)
        splitLaporan.Panel2.ResumeLayout(False)
        CType(splitLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        splitLaporan.ResumeLayout(False)
        pnlFormLaporan.ResumeLayout(False)
        pnlFormLaporan.PerformLayout()
        CType(tbPanik, System.ComponentModel.ISupportInitialize).EndInit()
        pnlPreview.ResumeLayout(False)
        tabMisi.ResumeLayout(False)
        pnlMisi.ResumeLayout(False)
        pnlMisi.PerformLayout()
        pnlBarMisi.ResumeLayout(False)
        pnlBarMisi.PerformLayout()
        pnlActionBar.ResumeLayout(False)
        pnlActionBar.PerformLayout()
        CType(gMisi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    ' ── Deklarasi field ───────────────────────────────────────────────────────
    Friend WithEvents tabMain         As System.Windows.Forms.TabControl
    Friend WithEvents tabLaporan      As System.Windows.Forms.TabPage
    Friend WithEvents splitLaporan    As System.Windows.Forms.SplitContainer
    Friend WithEvents pnlFormLaporan  As System.Windows.Forms.Panel
    Friend WithEvents lblKlien        As System.Windows.Forms.Label
    Friend WithEvents tKlien          As ReaLTaiizor.Controls.NightTextBox
    Friend WithEvents lblKontak       As System.Windows.Forms.Label
    Friend WithEvents tKontak         As ReaLTaiizor.Controls.NightTextBox
    Friend WithEvents lblProp         As System.Windows.Forms.Label
    Friend WithEvents tProp           As ReaLTaiizor.Controls.NightTextBox
    Friend WithEvents lblAlamat       As System.Windows.Forms.Label
    Friend WithEvents tAlamat         As ReaLTaiizor.Controls.NightTextBox
    Friend WithEvents lblJenisProp    As System.Windows.Forms.Label
    Friend WithEvents cProp           As System.Windows.Forms.ComboBox
    Friend WithEvents lblEntitas      As System.Windows.Forms.Label
    Friend WithEvents cEnt            As System.Windows.Forms.ComboBox
    Friend WithEvents lblPanikTitle   As System.Windows.Forms.Label
    Friend WithEvents tbPanik         As System.Windows.Forms.TrackBar
    Friend WithEvents lblPanik        As System.Windows.Forms.Label
    Friend WithEvents lblGejalaTitle  As System.Windows.Forms.Label
    Friend WithEvents pnlGejala       As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents lblDesk         As System.Windows.Forms.Label
    Friend WithEvents tDesk           As ReaLTaiizor.Controls.NightTextBox
    Friend WithEvents btnSimpan       As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents pnlPreview      As System.Windows.Forms.Panel
    Friend WithEvents lblPreviewTitle As System.Windows.Forms.Label
    Friend WithEvents preview         As System.Windows.Forms.RichTextBox
    Friend WithEvents tabMisi         As System.Windows.Forms.TabPage
    Friend WithEvents pnlMisi         As System.Windows.Forms.Panel
    Friend WithEvents pnlBarMisi      As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents cStatus         As System.Windows.Forms.ComboBox
    Friend WithEvents cTier           As System.Windows.Forms.ComboBox
    Friend WithEvents tCari           As ReaLTaiizor.Controls.NightTextBox
    Friend WithEvents lblDari         As System.Windows.Forms.Label
    Friend WithEvents dDari           As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSampai       As System.Windows.Forms.Label
    Friend WithEvents dSampai         As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkAktif        As System.Windows.Forms.CheckBox
    Friend WithEvents pnlActionBar    As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnCari         As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnTugaskan     As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnBatalkan     As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents gMisi           As System.Windows.Forms.DataGridView
End Class
