<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class KepalaPanel
    Inherits System.Windows.Forms.UserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        components = New System.ComponentModel.Container()
        tabSelector = New MaterialSkin.Controls.MaterialTabSelector()
        tabControl = New MaterialSkin.Controls.MaterialTabControl()
        tabDash = New System.Windows.Forms.TabPage()
        barisKpiDash = New System.Windows.Forms.FlowLayoutPanel()
        kKasus = New BIKA.KpiCard()
        kWinrate = New BIKA.KpiCard()
        kUntung = New BIKA.KpiCard()
        headerMarkas = New System.Windows.Forms.Panel()
        btnSegarDash = New System.Windows.Forms.Button()
        lblSubMarkas = New System.Windows.Forms.Label()
        lblJudulMarkas = New System.Windows.Forms.Label()
        tabKarantina = New System.Windows.Forms.TabPage()
        tblSel = New System.Windows.Forms.TableLayoutPanel()
        barKar = New BIKA.GamePanel()
        flBarKar = New System.Windows.Forms.FlowLayoutPanel()
        btnSegarKar = New System.Windows.Forms.Button()
        btnRehab = New System.Windows.Forms.Button()
        btnSegel = New System.Windows.Forms.Button()
        headerKarantina = New System.Windows.Forms.Panel()
        lblSubKar = New System.Windows.Forms.Label()
        lblJudulKar = New System.Windows.Forms.Label()
        tabKoleksi = New System.Windows.Forms.TabPage()
        papanKoleksi = New System.Windows.Forms.FlowLayoutPanel()
        barKoleksi = New BIKA.GamePanel()
        flBarKoleksi = New System.Windows.Forms.FlowLayoutPanel()
        btnSegarKoleksi = New System.Windows.Forms.Button()
        lblInfoKoleksi = New System.Windows.Forms.Label()
        tabInv = New System.Windows.Forms.TabPage()
        gInv = New System.Windows.Forms.DataGridView()
        barInv = New BIKA.GamePanel()
        flBarInv = New System.Windows.Forms.FlowLayoutPanel()
        btnSegarInv = New System.Windows.Forms.Button()
        btnLunas = New System.Windows.Forms.Button()
        btnCetakInvoice = New System.Windows.Forms.Button()
        btnCetakSertifikat = New System.Windows.Forms.Button()
        tabMaster = New System.Windows.Forms.TabPage()
        gMaster = New System.Windows.Forms.DataGridView()
        barMaster = New BIKA.GamePanel()
        flBarMaster = New System.Windows.Forms.FlowLayoutPanel()
        cTabel = New System.Windows.Forms.ComboBox()
        btnMuatMaster = New System.Windows.Forms.Button()
        btnTambahMaster = New System.Windows.Forms.Button()
        btnUbahMaster = New System.Windows.Forms.Button()
        tabLap = New System.Windows.Forms.TabPage()
        gLap = New System.Windows.Forms.DataGridView()
        barLap = New BIKA.GamePanel()
        flBarLap = New System.Windows.Forms.FlowLayoutPanel()
        cLap = New System.Windows.Forms.ComboBox()
        btnTampilLap = New System.Windows.Forms.Button()
        btnEksporLap = New System.Windows.Forms.Button()
        tabAudit = New System.Windows.Forms.TabPage()
        gAudit = New System.Windows.Forms.DataGridView()
        barAudit = New BIKA.GamePanel()
        flBarAudit = New System.Windows.Forms.FlowLayoutPanel()
        btnSegarAudit = New System.Windows.Forms.Button()
        tmr = New System.Windows.Forms.Timer(components)
        tabControl.SuspendLayout()
        tabDash.SuspendLayout()
        barisKpiDash.SuspendLayout()
        headerMarkas.SuspendLayout()
        tabKarantina.SuspendLayout()
        barKar.SuspendLayout()
        flBarKar.SuspendLayout()
        headerKarantina.SuspendLayout()
        tabKoleksi.SuspendLayout()
        barKoleksi.SuspendLayout()
        flBarKoleksi.SuspendLayout()
        tabInv.SuspendLayout()
        CType(gInv, System.ComponentModel.ISupportInitialize).BeginInit()
        barInv.SuspendLayout()
        flBarInv.SuspendLayout()
        tabMaster.SuspendLayout()
        CType(gMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        barMaster.SuspendLayout()
        flBarMaster.SuspendLayout()
        tabLap.SuspendLayout()
        CType(gLap, System.ComponentModel.ISupportInitialize).BeginInit()
        barLap.SuspendLayout()
        flBarLap.SuspendLayout()
        tabAudit.SuspendLayout()
        CType(gAudit, System.ComponentModel.ISupportInitialize).BeginInit()
        barAudit.SuspendLayout()
        flBarAudit.SuspendLayout()
        SuspendLayout()
        '
        'tabSelector
        '
        tabSelector.BaseTabControl = tabControl
        tabSelector.CharacterCasing = MaterialSkin.Controls.MaterialTabSelector.CustomCharacterCasing.Normal
        tabSelector.Depth = 0
        tabSelector.Dock = System.Windows.Forms.DockStyle.Top
        tabSelector.Font = New System.Drawing.Font("Roboto", 14.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        tabSelector.Location = New System.Drawing.Point(0, 0)
        tabSelector.MouseState = MaterialSkin.MouseState.HOVER
        tabSelector.Name = "tabSelector"
        tabSelector.Size = New System.Drawing.Size(1240, 48)
        tabSelector.TabIndex = 0
        tabSelector.Text = "MaterialTabSelector1"
        '
        'tabControl
        '
        tabControl.Controls.Add(tabDash)
        tabControl.Controls.Add(tabKarantina)
        tabControl.Controls.Add(tabKoleksi)
        tabControl.Controls.Add(tabInv)
        tabControl.Controls.Add(tabMaster)
        tabControl.Controls.Add(tabLap)
        tabControl.Controls.Add(tabAudit)
        tabControl.Depth = 0
        tabControl.Dock = System.Windows.Forms.DockStyle.Fill
        tabControl.Location = New System.Drawing.Point(0, 48)
        tabControl.MouseState = MaterialSkin.MouseState.HOVER
        tabControl.Name = "tabControl"
        tabControl.SelectedIndex = 0
        tabControl.Size = New System.Drawing.Size(1240, 712)
        tabControl.TabIndex = 1
        '
        'tabDash
        '
        tabDash.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        tabDash.Controls.Add(barisKpiDash)
        tabDash.Controls.Add(headerMarkas)
        tabDash.Location = New System.Drawing.Point(4, 24)
        tabDash.Name = "tabDash"
        tabDash.Size = New System.Drawing.Size(1232, 684)
        tabDash.TabIndex = 0
        tabDash.Text = "Dashboard"
        '
        'barisKpiDash
        '
        barisKpiDash.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        barisKpiDash.Controls.Add(kKasus)
        barisKpiDash.Controls.Add(kWinrate)
        barisKpiDash.Controls.Add(kUntung)
        barisKpiDash.Dock = System.Windows.Forms.DockStyle.Top
        barisKpiDash.Location = New System.Drawing.Point(0, 132)
        barisKpiDash.Name = "barisKpiDash"
        barisKpiDash.Padding = New System.Windows.Forms.Padding(12, 12, 12, 12)
        barisKpiDash.Size = New System.Drawing.Size(1232, 134)
        barisKpiDash.TabIndex = 1
        barisKpiDash.WrapContents = False
        '
        'kKasus
        '
        kKasus.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        kKasus.Location = New System.Drawing.Point(20, 20)
        kKasus.Margin = New System.Windows.Forms.Padding(8)
        kKasus.Name = "kKasus"
        kKasus.Radius = 12
        kKasus.Size = New System.Drawing.Size(360, 108)
        kKasus.TabIndex = 0
        kKasus.TebalBorder = 1.0F
        kKasus.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'kWinrate
        '
        kWinrate.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        kWinrate.Location = New System.Drawing.Point(396, 20)
        kWinrate.Margin = New System.Windows.Forms.Padding(8)
        kWinrate.Name = "kWinrate"
        kWinrate.Radius = 12
        kWinrate.Size = New System.Drawing.Size(360, 108)
        kWinrate.TabIndex = 1
        kWinrate.TebalBorder = 1.0F
        kWinrate.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'kUntung
        '
        kUntung.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        kUntung.Location = New System.Drawing.Point(772, 20)
        kUntung.Margin = New System.Windows.Forms.Padding(8)
        kUntung.Name = "kUntung"
        kUntung.Radius = 12
        kUntung.Size = New System.Drawing.Size(360, 108)
        kUntung.TabIndex = 2
        kUntung.TebalBorder = 1.0F
        kUntung.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'headerMarkas
        '
        headerMarkas.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        headerMarkas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        headerMarkas.Controls.Add(btnSegarDash)
        headerMarkas.Controls.Add(lblSubMarkas)
        headerMarkas.Controls.Add(lblJudulMarkas)
        headerMarkas.Dock = System.Windows.Forms.DockStyle.Top
        headerMarkas.Location = New System.Drawing.Point(0, 0)
        headerMarkas.Name = "headerMarkas"
        headerMarkas.Size = New System.Drawing.Size(1232, 132)
        headerMarkas.TabIndex = 0
        '
        'btnSegarDash
        '
        btnSegarDash.AutoSize = True
        btnSegarDash.BackColor = System.Drawing.Color.FromArgb(0, 77, 64)
        btnSegarDash.Cursor = System.Windows.Forms.Cursors.Hand
        btnSegarDash.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnSegarDash.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnSegarDash.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnSegarDash.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnSegarDash.Location = New System.Drawing.Point(24, 94)
        btnSegarDash.Name = "btnSegarDash"
        btnSegarDash.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnSegarDash.Size = New System.Drawing.Size(95, 29)
        btnSegarDash.TabIndex = 2
        btnSegarDash.Text = "SEGARKAN"
        btnSegarDash.UseVisualStyleBackColor = False
        '
        'lblSubMarkas
        '
        lblSubMarkas.AutoSize = True
        lblSubMarkas.BackColor = System.Drawing.Color.FromArgb(140, 13, 18, 22)
        lblSubMarkas.Font = New System.Drawing.Font("Segoe UI", 10.5F)
        lblSubMarkas.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        lblSubMarkas.Location = New System.Drawing.Point(24, 66)
        lblSubMarkas.Name = "lblSubMarkas"
        lblSubMarkas.Size = New System.Drawing.Size(374, 19)
        lblSubMarkas.TabIndex = 1
        lblSubMarkas.Text = "Biro Investigasi & Karantina Anomali  •  Dashboard Kepala Biro"
        '
        'lblJudulMarkas
        '
        lblJudulMarkas.AutoSize = True
        lblJudulMarkas.BackColor = System.Drawing.Color.FromArgb(140, 13, 18, 22)
        lblJudulMarkas.Font = New System.Drawing.Font("Segoe UI", 22.0F, System.Drawing.FontStyle.Bold)
        lblJudulMarkas.ForeColor = System.Drawing.Color.White
        lblJudulMarkas.Location = New System.Drawing.Point(22, 22)
        lblJudulMarkas.Name = "lblJudulMarkas"
        lblJudulMarkas.Size = New System.Drawing.Size(203, 41)
        lblJudulMarkas.TabIndex = 0
        lblJudulMarkas.Text = "MARKAS BIKA"
        '
        'tabKarantina
        '
        tabKarantina.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        tabKarantina.Controls.Add(tblSel)
        tabKarantina.Controls.Add(barKar)
        tabKarantina.Controls.Add(headerKarantina)
        tabKarantina.Location = New System.Drawing.Point(4, 24)
        tabKarantina.Name = "tabKarantina"
        tabKarantina.Size = New System.Drawing.Size(1232, 684)
        tabKarantina.TabIndex = 3
        tabKarantina.Text = "Karantina"
        '
        'tblSel
        '
        tblSel.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        tblSel.ColumnCount = 3
        tblSel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F))
        tblSel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F))
        tblSel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F))
        tblSel.Dock = System.Windows.Forms.DockStyle.Fill
        tblSel.Location = New System.Drawing.Point(0, 162)
        tblSel.Name = "tblSel"
        tblSel.Padding = New System.Windows.Forms.Padding(12)
        tblSel.RowCount = 2
        tblSel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0F))
        tblSel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0F))
        tblSel.Size = New System.Drawing.Size(1232, 522)
        tblSel.TabIndex = 3
        '
        'barKar
        '
        barKar.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        barKar.Controls.Add(flBarKar)
        barKar.Dock = System.Windows.Forms.DockStyle.Top
        barKar.Location = New System.Drawing.Point(0, 104)
        barKar.Name = "barKar"
        barKar.Radius = 0
        barKar.Size = New System.Drawing.Size(1232, 58)
        barKar.TabIndex = 2
        barKar.TebalBorder = 1.0F
        barKar.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'flBarKar
        '
        flBarKar.BackColor = System.Drawing.Color.Transparent
        flBarKar.Controls.Add(btnSegarKar)
        flBarKar.Controls.Add(btnRehab)
        flBarKar.Controls.Add(btnSegel)
        flBarKar.Dock = System.Windows.Forms.DockStyle.Fill
        flBarKar.Location = New System.Drawing.Point(0, 0)
        flBarKar.Name = "flBarKar"
        flBarKar.Padding = New System.Windows.Forms.Padding(10)
        flBarKar.Size = New System.Drawing.Size(1232, 58)
        flBarKar.TabIndex = 0
        '
        'btnSegarKar
        '
        btnSegarKar.AutoSize = True
        btnSegarKar.BackColor = System.Drawing.Color.FromArgb(0, 77, 64)
        btnSegarKar.Cursor = System.Windows.Forms.Cursors.Hand
        btnSegarKar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnSegarKar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnSegarKar.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnSegarKar.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnSegarKar.Location = New System.Drawing.Point(14, 14)
        btnSegarKar.Margin = New System.Windows.Forms.Padding(4)
        btnSegarKar.Name = "btnSegarKar"
        btnSegarKar.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnSegarKar.Size = New System.Drawing.Size(95, 29)
        btnSegarKar.TabIndex = 0
        btnSegarKar.Text = "SEGARKAN"
        btnSegarKar.UseVisualStyleBackColor = False
        '
        'btnRehab
        '
        btnRehab.AutoSize = True
        btnRehab.BackColor = System.Drawing.Color.FromArgb(0, 77, 64)
        btnRehab.Cursor = System.Windows.Forms.Cursors.Hand
        btnRehab.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnRehab.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnRehab.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnRehab.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnRehab.Location = New System.Drawing.Point(117, 14)
        btnRehab.Margin = New System.Windows.Forms.Padding(4)
        btnRehab.Name = "btnRehab"
        btnRehab.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnRehab.Size = New System.Drawing.Size(156, 29)
        btnRehab.TabIndex = 1
        btnRehab.Text = "MULAI REHABILITASI"
        btnRehab.UseVisualStyleBackColor = False
        '
        'btnSegel
        '
        btnSegel.AutoSize = True
        btnSegel.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        btnSegel.Cursor = System.Windows.Forms.Cursors.Hand
        btnSegel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(55, 71, 79)
        btnSegel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnSegel.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnSegel.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        btnSegel.Location = New System.Drawing.Point(281, 14)
        btnSegel.Margin = New System.Windows.Forms.Padding(4)
        btnSegel.Name = "btnSegel"
        btnSegel.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnSegel.Size = New System.Drawing.Size(151, 29)
        btnSegel.TabIndex = 2
        btnSegel.Text = "PERBARUI SEGEL SEL"
        btnSegel.UseVisualStyleBackColor = False
        '
        'headerKarantina
        '
        headerKarantina.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        headerKarantina.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        headerKarantina.Controls.Add(lblSubKar)
        headerKarantina.Controls.Add(lblJudulKar)
        headerKarantina.Dock = System.Windows.Forms.DockStyle.Top
        headerKarantina.Location = New System.Drawing.Point(0, 0)
        headerKarantina.Name = "headerKarantina"
        headerKarantina.Size = New System.Drawing.Size(1232, 104)
        headerKarantina.TabIndex = 0
        '
        'lblSubKar
        '
        lblSubKar.AutoSize = True
        lblSubKar.BackColor = System.Drawing.Color.FromArgb(140, 13, 18, 22)
        lblSubKar.Font = New System.Drawing.Font("Segoe UI", 10.0F)
        lblSubKar.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        lblSubKar.Location = New System.Drawing.Point(22, 54)
        lblSubKar.Name = "lblSubKar"
        lblSubKar.Size = New System.Drawing.Size(447, 19)
        lblSubKar.TabIndex = 1
        lblSubKar.Text = "Sel containment entitas jahat  •  pantau integritas segel, rehabilitasi yang siap"
        '
        'lblJudulKar
        '
        lblJudulKar.AutoSize = True
        lblJudulKar.BackColor = System.Drawing.Color.FromArgb(140, 13, 18, 22)
        lblJudulKar.Font = New System.Drawing.Font("Segoe UI", 19.0F, System.Drawing.FontStyle.Bold)
        lblJudulKar.ForeColor = System.Drawing.Color.White
        lblJudulKar.Location = New System.Drawing.Point(20, 18)
        lblJudulKar.Name = "lblJudulKar"
        lblJudulKar.Size = New System.Drawing.Size(277, 36)
        lblJudulKar.TabIndex = 0
        lblJudulKar.Text = "FASILITAS KARANTINA"
        '
        'tabKoleksi
        '
        tabKoleksi.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        tabKoleksi.Controls.Add(papanKoleksi)
        tabKoleksi.Controls.Add(barKoleksi)
        tabKoleksi.Location = New System.Drawing.Point(4, 24)
        tabKoleksi.Name = "tabKoleksi"
        tabKoleksi.Size = New System.Drawing.Size(1232, 684)
        tabKoleksi.TabIndex = 4
        tabKoleksi.Text = "Koleksi"
        '
        'papanKoleksi
        '
        papanKoleksi.AutoScroll = True
        papanKoleksi.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        papanKoleksi.Dock = System.Windows.Forms.DockStyle.Fill
        papanKoleksi.Location = New System.Drawing.Point(0, 58)
        papanKoleksi.Name = "papanKoleksi"
        papanKoleksi.Padding = New System.Windows.Forms.Padding(12)
        papanKoleksi.Size = New System.Drawing.Size(1232, 626)
        papanKoleksi.TabIndex = 1
        '
        'barKoleksi
        '
        barKoleksi.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        barKoleksi.Controls.Add(flBarKoleksi)
        barKoleksi.Dock = System.Windows.Forms.DockStyle.Top
        barKoleksi.Location = New System.Drawing.Point(0, 0)
        barKoleksi.Name = "barKoleksi"
        barKoleksi.Radius = 0
        barKoleksi.Size = New System.Drawing.Size(1232, 58)
        barKoleksi.TabIndex = 0
        barKoleksi.TebalBorder = 1.0F
        barKoleksi.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'flBarKoleksi
        '
        flBarKoleksi.BackColor = System.Drawing.Color.Transparent
        flBarKoleksi.Controls.Add(btnSegarKoleksi)
        flBarKoleksi.Controls.Add(lblInfoKoleksi)
        flBarKoleksi.Dock = System.Windows.Forms.DockStyle.Fill
        flBarKoleksi.Location = New System.Drawing.Point(0, 0)
        flBarKoleksi.Name = "flBarKoleksi"
        flBarKoleksi.Padding = New System.Windows.Forms.Padding(10)
        flBarKoleksi.Size = New System.Drawing.Size(1232, 58)
        flBarKoleksi.TabIndex = 0
        '
        'btnSegarKoleksi
        '
        btnSegarKoleksi.AutoSize = True
        btnSegarKoleksi.BackColor = System.Drawing.Color.FromArgb(0, 77, 64)
        btnSegarKoleksi.Cursor = System.Windows.Forms.Cursors.Hand
        btnSegarKoleksi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnSegarKoleksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnSegarKoleksi.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnSegarKoleksi.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnSegarKoleksi.Location = New System.Drawing.Point(14, 14)
        btnSegarKoleksi.Margin = New System.Windows.Forms.Padding(4)
        btnSegarKoleksi.Name = "btnSegarKoleksi"
        btnSegarKoleksi.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnSegarKoleksi.Size = New System.Drawing.Size(95, 29)
        btnSegarKoleksi.TabIndex = 0
        btnSegarKoleksi.Text = "SEGARKAN"
        btnSegarKoleksi.UseVisualStyleBackColor = False
        '
        'lblInfoKoleksi
        '
        lblInfoKoleksi.AutoSize = True
        lblInfoKoleksi.BackColor = System.Drawing.Color.Transparent
        lblInfoKoleksi.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        lblInfoKoleksi.ForeColor = System.Drawing.Color.FromArgb(144, 164, 174)
        lblInfoKoleksi.Location = New System.Drawing.Point(121, 20)
        lblInfoKoleksi.Margin = New System.Windows.Forms.Padding(8, 10, 4, 4)
        lblInfoKoleksi.Name = "lblInfoKoleksi"
        lblInfoKoleksi.Size = New System.Drawing.Size(150, 17)
        lblInfoKoleksi.TabIndex = 1
        lblInfoKoleksi.Text = "Rak Koleksi Jinak BIKA"
        '
        'tabInv
        '
        tabInv.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        tabInv.Controls.Add(gInv)
        tabInv.Controls.Add(barInv)
        tabInv.Location = New System.Drawing.Point(4, 24)
        tabInv.Name = "tabInv"
        tabInv.Size = New System.Drawing.Size(1232, 684)
        tabInv.TabIndex = 4
        tabInv.Text = "Pembayaran & Invoice"
        '
        'gInv
        '
        gInv.AllowUserToAddRows = False
        gInv.AllowUserToDeleteRows = False
        gInv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        gInv.BackgroundColor = System.Drawing.Color.FromArgb(24, 33, 39)
        gInv.BorderStyle = System.Windows.Forms.BorderStyle.None
        gInv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        gInv.Dock = System.Windows.Forms.DockStyle.Fill
        gInv.EnableHeadersVisualStyles = False
        gInv.Location = New System.Drawing.Point(0, 58)
        gInv.MultiSelect = False
        gInv.Name = "gInv"
        gInv.ReadOnly = True
        gInv.RowHeadersVisible = False
        gInv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        gInv.Size = New System.Drawing.Size(1232, 626)
        gInv.TabIndex = 1
        '
        'barInv
        '
        barInv.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        barInv.Controls.Add(flBarInv)
        barInv.Dock = System.Windows.Forms.DockStyle.Top
        barInv.Location = New System.Drawing.Point(0, 0)
        barInv.Name = "barInv"
        barInv.Radius = 0
        barInv.Size = New System.Drawing.Size(1232, 58)
        barInv.TabIndex = 0
        barInv.TebalBorder = 1.0F
        barInv.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'flBarInv
        '
        flBarInv.BackColor = System.Drawing.Color.Transparent
        flBarInv.Controls.Add(btnSegarInv)
        flBarInv.Controls.Add(btnLunas)
        flBarInv.Controls.Add(btnCetakInvoice)
        flBarInv.Controls.Add(btnCetakSertifikat)
        flBarInv.Dock = System.Windows.Forms.DockStyle.Fill
        flBarInv.Location = New System.Drawing.Point(0, 0)
        flBarInv.Name = "flBarInv"
        flBarInv.Padding = New System.Windows.Forms.Padding(10)
        flBarInv.Size = New System.Drawing.Size(1232, 58)
        flBarInv.TabIndex = 0
        '
        'btnSegarInv
        '
        btnSegarInv.AutoSize = True
        btnSegarInv.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        btnSegarInv.Cursor = System.Windows.Forms.Cursors.Hand
        btnSegarInv.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(55, 71, 79)
        btnSegarInv.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnSegarInv.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnSegarInv.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        btnSegarInv.Location = New System.Drawing.Point(14, 14)
        btnSegarInv.Margin = New System.Windows.Forms.Padding(4)
        btnSegarInv.Name = "btnSegarInv"
        btnSegarInv.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnSegarInv.Size = New System.Drawing.Size(95, 29)
        btnSegarInv.TabIndex = 0
        btnSegarInv.Text = "SEGARKAN"
        btnSegarInv.UseVisualStyleBackColor = False
        '
        'btnLunas
        '
        btnLunas.AutoSize = True
        btnLunas.BackColor = System.Drawing.Color.FromArgb(0, 77, 64)
        btnLunas.Cursor = System.Windows.Forms.Cursors.Hand
        btnLunas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnLunas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnLunas.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnLunas.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnLunas.Location = New System.Drawing.Point(117, 14)
        btnLunas.Margin = New System.Windows.Forms.Padding(4)
        btnLunas.Name = "btnLunas"
        btnLunas.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnLunas.Size = New System.Drawing.Size(112, 29)
        btnLunas.TabIndex = 1
        btnLunas.Text = "BAYAR LUNAS"
        btnLunas.UseVisualStyleBackColor = False
        '
        'btnCetakInvoice
        '
        btnCetakInvoice.AutoSize = True
        btnCetakInvoice.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        btnCetakInvoice.Cursor = System.Windows.Forms.Cursors.Hand
        btnCetakInvoice.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(55, 71, 79)
        btnCetakInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnCetakInvoice.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnCetakInvoice.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        btnCetakInvoice.Location = New System.Drawing.Point(237, 14)
        btnCetakInvoice.Margin = New System.Windows.Forms.Padding(4)
        btnCetakInvoice.Name = "btnCetakInvoice"
        btnCetakInvoice.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnCetakInvoice.Size = New System.Drawing.Size(156, 29)
        btnCetakInvoice.TabIndex = 2
        btnCetakInvoice.Text = "CETAK INVOICE (PDF)"
        btnCetakInvoice.UseVisualStyleBackColor = False
        '
        'btnCetakSertifikat
        '
        btnCetakSertifikat.AutoSize = True
        btnCetakSertifikat.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        btnCetakSertifikat.Cursor = System.Windows.Forms.Cursors.Hand
        btnCetakSertifikat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(55, 71, 79)
        btnCetakSertifikat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnCetakSertifikat.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnCetakSertifikat.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        btnCetakSertifikat.Location = New System.Drawing.Point(401, 14)
        btnCetakSertifikat.Margin = New System.Windows.Forms.Padding(4)
        btnCetakSertifikat.Name = "btnCetakSertifikat"
        btnCetakSertifikat.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnCetakSertifikat.Size = New System.Drawing.Size(172, 29)
        btnCetakSertifikat.TabIndex = 3
        btnCetakSertifikat.Text = "CETAK SERTIFIKAT (PDF)"
        btnCetakSertifikat.UseVisualStyleBackColor = False
        '
        'tabMaster
        '
        tabMaster.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        tabMaster.Controls.Add(gMaster)
        tabMaster.Controls.Add(barMaster)
        tabMaster.Location = New System.Drawing.Point(4, 24)
        tabMaster.Name = "tabMaster"
        tabMaster.Size = New System.Drawing.Size(1232, 684)
        tabMaster.TabIndex = 5
        tabMaster.Text = "Master Data & Tarif"
        '
        'gMaster
        '
        gMaster.AllowUserToAddRows = False
        gMaster.AllowUserToDeleteRows = False
        gMaster.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        gMaster.BackgroundColor = System.Drawing.Color.FromArgb(24, 33, 39)
        gMaster.BorderStyle = System.Windows.Forms.BorderStyle.None
        gMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        gMaster.Dock = System.Windows.Forms.DockStyle.Fill
        gMaster.EnableHeadersVisualStyles = False
        gMaster.Location = New System.Drawing.Point(0, 58)
        gMaster.MultiSelect = False
        gMaster.Name = "gMaster"
        gMaster.ReadOnly = True
        gMaster.RowHeadersVisible = False
        gMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        gMaster.Size = New System.Drawing.Size(1232, 626)
        gMaster.TabIndex = 1
        '
        'barMaster
        '
        barMaster.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        barMaster.Controls.Add(flBarMaster)
        barMaster.Dock = System.Windows.Forms.DockStyle.Top
        barMaster.Location = New System.Drawing.Point(0, 0)
        barMaster.Name = "barMaster"
        barMaster.Radius = 0
        barMaster.Size = New System.Drawing.Size(1232, 58)
        barMaster.TabIndex = 0
        barMaster.TebalBorder = 1.0F
        barMaster.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'flBarMaster
        '
        flBarMaster.BackColor = System.Drawing.Color.Transparent
        flBarMaster.Controls.Add(cTabel)
        flBarMaster.Controls.Add(btnMuatMaster)
        flBarMaster.Controls.Add(btnTambahMaster)
        flBarMaster.Controls.Add(btnUbahMaster)
        flBarMaster.Dock = System.Windows.Forms.DockStyle.Fill
        flBarMaster.Location = New System.Drawing.Point(0, 0)
        flBarMaster.Name = "flBarMaster"
        flBarMaster.Padding = New System.Windows.Forms.Padding(10)
        flBarMaster.Size = New System.Drawing.Size(1232, 58)
        flBarMaster.TabIndex = 0
        '
        'cTabel
        '
        cTabel.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        cTabel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        cTabel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        cTabel.Font = New System.Drawing.Font("Segoe UI", 10.0F)
        cTabel.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        cTabel.FormattingEnabled = True
        cTabel.Location = New System.Drawing.Point(14, 14)
        cTabel.Margin = New System.Windows.Forms.Padding(4)
        cTabel.Name = "cTabel"
        cTabel.Size = New System.Drawing.Size(240, 25)
        cTabel.TabIndex = 0
        '
        'btnMuatMaster
        '
        btnMuatMaster.AutoSize = True
        btnMuatMaster.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        btnMuatMaster.Cursor = System.Windows.Forms.Cursors.Hand
        btnMuatMaster.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(55, 71, 79)
        btnMuatMaster.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnMuatMaster.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnMuatMaster.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        btnMuatMaster.Location = New System.Drawing.Point(262, 14)
        btnMuatMaster.Margin = New System.Windows.Forms.Padding(4)
        btnMuatMaster.Name = "btnMuatMaster"
        btnMuatMaster.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnMuatMaster.Size = New System.Drawing.Size(66, 29)
        btnMuatMaster.TabIndex = 1
        btnMuatMaster.Text = "MUAT"
        btnMuatMaster.UseVisualStyleBackColor = False
        '
        'btnTambahMaster
        '
        btnTambahMaster.AutoSize = True
        btnTambahMaster.BackColor = System.Drawing.Color.FromArgb(0, 77, 64)
        btnTambahMaster.Cursor = System.Windows.Forms.Cursors.Hand
        btnTambahMaster.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnTambahMaster.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnTambahMaster.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnTambahMaster.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnTambahMaster.Location = New System.Drawing.Point(336, 14)
        btnTambahMaster.Margin = New System.Windows.Forms.Padding(4)
        btnTambahMaster.Name = "btnTambahMaster"
        btnTambahMaster.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnTambahMaster.Size = New System.Drawing.Size(81, 29)
        btnTambahMaster.TabIndex = 2
        btnTambahMaster.Text = "TAMBAH"
        btnTambahMaster.UseVisualStyleBackColor = False
        '
        'btnUbahMaster
        '
        btnUbahMaster.AutoSize = True
        btnUbahMaster.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        btnUbahMaster.Cursor = System.Windows.Forms.Cursors.Hand
        btnUbahMaster.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(55, 71, 79)
        btnUbahMaster.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnUbahMaster.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnUbahMaster.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        btnUbahMaster.Location = New System.Drawing.Point(425, 14)
        btnUbahMaster.Margin = New System.Windows.Forms.Padding(4)
        btnUbahMaster.Name = "btnUbahMaster"
        btnUbahMaster.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnUbahMaster.Size = New System.Drawing.Size(64, 29)
        btnUbahMaster.TabIndex = 3
        btnUbahMaster.Text = "UBAH"
        btnUbahMaster.UseVisualStyleBackColor = False
        '
        'tabLap
        '
        tabLap.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        tabLap.Controls.Add(gLap)
        tabLap.Controls.Add(barLap)
        tabLap.Location = New System.Drawing.Point(4, 24)
        tabLap.Name = "tabLap"
        tabLap.Size = New System.Drawing.Size(1232, 684)
        tabLap.TabIndex = 6
        tabLap.Text = "Laporan"
        '
        'gLap
        '
        gLap.AllowUserToAddRows = False
        gLap.AllowUserToDeleteRows = False
        gLap.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        gLap.BackgroundColor = System.Drawing.Color.FromArgb(24, 33, 39)
        gLap.BorderStyle = System.Windows.Forms.BorderStyle.None
        gLap.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        gLap.Dock = System.Windows.Forms.DockStyle.Fill
        gLap.EnableHeadersVisualStyles = False
        gLap.Location = New System.Drawing.Point(0, 58)
        gLap.MultiSelect = False
        gLap.Name = "gLap"
        gLap.ReadOnly = True
        gLap.RowHeadersVisible = False
        gLap.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        gLap.Size = New System.Drawing.Size(1232, 626)
        gLap.TabIndex = 1
        '
        'barLap
        '
        barLap.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        barLap.Controls.Add(flBarLap)
        barLap.Dock = System.Windows.Forms.DockStyle.Top
        barLap.Location = New System.Drawing.Point(0, 0)
        barLap.Name = "barLap"
        barLap.Radius = 0
        barLap.Size = New System.Drawing.Size(1232, 58)
        barLap.TabIndex = 0
        barLap.TebalBorder = 1.0F
        barLap.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'flBarLap
        '
        flBarLap.BackColor = System.Drawing.Color.Transparent
        flBarLap.Controls.Add(cLap)
        flBarLap.Controls.Add(btnTampilLap)
        flBarLap.Controls.Add(btnEksporLap)
        flBarLap.Dock = System.Windows.Forms.DockStyle.Fill
        flBarLap.Location = New System.Drawing.Point(0, 0)
        flBarLap.Name = "flBarLap"
        flBarLap.Padding = New System.Windows.Forms.Padding(10)
        flBarLap.Size = New System.Drawing.Size(1232, 58)
        flBarLap.TabIndex = 0
        '
        'cLap
        '
        cLap.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        cLap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        cLap.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        cLap.Font = New System.Drawing.Font("Segoe UI", 10.0F)
        cLap.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        cLap.FormattingEnabled = True
        cLap.Location = New System.Drawing.Point(14, 14)
        cLap.Margin = New System.Windows.Forms.Padding(4)
        cLap.Name = "cLap"
        cLap.Size = New System.Drawing.Size(260, 25)
        cLap.TabIndex = 0
        '
        'btnTampilLap
        '
        btnTampilLap.AutoSize = True
        btnTampilLap.BackColor = System.Drawing.Color.FromArgb(0, 77, 64)
        btnTampilLap.Cursor = System.Windows.Forms.Cursors.Hand
        btnTampilLap.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnTampilLap.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnTampilLap.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnTampilLap.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnTampilLap.Location = New System.Drawing.Point(282, 14)
        btnTampilLap.Margin = New System.Windows.Forms.Padding(4)
        btnTampilLap.Name = "btnTampilLap"
        btnTampilLap.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnTampilLap.Size = New System.Drawing.Size(98, 29)
        btnTampilLap.TabIndex = 1
        btnTampilLap.Text = "TAMPILKAN"
        btnTampilLap.UseVisualStyleBackColor = False
        '
        'btnEksporLap
        '
        btnEksporLap.AutoSize = True
        btnEksporLap.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        btnEksporLap.Cursor = System.Windows.Forms.Cursors.Hand
        btnEksporLap.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(55, 71, 79)
        btnEksporLap.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnEksporLap.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnEksporLap.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        btnEksporLap.Location = New System.Drawing.Point(388, 14)
        btnEksporLap.Margin = New System.Windows.Forms.Padding(4)
        btnEksporLap.Name = "btnEksporLap"
        btnEksporLap.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnEksporLap.Size = New System.Drawing.Size(102, 29)
        btnEksporLap.TabIndex = 2
        btnEksporLap.Text = "EKSPOR CSV"
        btnEksporLap.UseVisualStyleBackColor = False
        '
        'tabAudit
        '
        tabAudit.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        tabAudit.Controls.Add(gAudit)
        tabAudit.Controls.Add(barAudit)
        tabAudit.Location = New System.Drawing.Point(4, 24)
        tabAudit.Name = "tabAudit"
        tabAudit.Size = New System.Drawing.Size(1232, 684)
        tabAudit.TabIndex = 7
        tabAudit.Text = "Audit"
        '
        'gAudit
        '
        gAudit.AllowUserToAddRows = False
        gAudit.AllowUserToDeleteRows = False
        gAudit.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        gAudit.BackgroundColor = System.Drawing.Color.FromArgb(24, 33, 39)
        gAudit.BorderStyle = System.Windows.Forms.BorderStyle.None
        gAudit.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        gAudit.Dock = System.Windows.Forms.DockStyle.Fill
        gAudit.EnableHeadersVisualStyles = False
        gAudit.Location = New System.Drawing.Point(0, 58)
        gAudit.MultiSelect = False
        gAudit.Name = "gAudit"
        gAudit.ReadOnly = True
        gAudit.RowHeadersVisible = False
        gAudit.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        gAudit.Size = New System.Drawing.Size(1232, 626)
        gAudit.TabIndex = 1
        '
        'barAudit
        '
        barAudit.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        barAudit.Controls.Add(flBarAudit)
        barAudit.Dock = System.Windows.Forms.DockStyle.Top
        barAudit.Location = New System.Drawing.Point(0, 0)
        barAudit.Name = "barAudit"
        barAudit.Radius = 0
        barAudit.Size = New System.Drawing.Size(1232, 58)
        barAudit.TabIndex = 0
        barAudit.TebalBorder = 1.0F
        barAudit.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'flBarAudit
        '
        flBarAudit.BackColor = System.Drawing.Color.Transparent
        flBarAudit.Controls.Add(btnSegarAudit)
        flBarAudit.Dock = System.Windows.Forms.DockStyle.Fill
        flBarAudit.Location = New System.Drawing.Point(0, 0)
        flBarAudit.Name = "flBarAudit"
        flBarAudit.Padding = New System.Windows.Forms.Padding(10)
        flBarAudit.Size = New System.Drawing.Size(1232, 58)
        flBarAudit.TabIndex = 0
        '
        'btnSegarAudit
        '
        btnSegarAudit.AutoSize = True
        btnSegarAudit.BackColor = System.Drawing.Color.FromArgb(0, 77, 64)
        btnSegarAudit.Cursor = System.Windows.Forms.Cursors.Hand
        btnSegarAudit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnSegarAudit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnSegarAudit.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnSegarAudit.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnSegarAudit.Location = New System.Drawing.Point(14, 14)
        btnSegarAudit.Margin = New System.Windows.Forms.Padding(4)
        btnSegarAudit.Name = "btnSegarAudit"
        btnSegarAudit.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnSegarAudit.Size = New System.Drawing.Size(95, 29)
        btnSegarAudit.TabIndex = 0
        btnSegarAudit.Text = "SEGARKAN"
        btnSegarAudit.UseVisualStyleBackColor = False
        '
        'tmr
        '
        tmr.Interval = 10000
        '
        'KepalaPanel
        '
        AutoScaleDimensions = New System.Drawing.SizeF(7.0F, 15.0F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        Controls.Add(tabControl)
        Controls.Add(tabSelector)
        Dock = System.Windows.Forms.DockStyle.Fill
        Name = "KepalaPanel"
        Size = New System.Drawing.Size(1240, 760)
        tabControl.ResumeLayout(False)
        tabDash.ResumeLayout(False)
        barisKpiDash.ResumeLayout(False)
        headerMarkas.ResumeLayout(False)
        headerMarkas.PerformLayout()
        tabKarantina.ResumeLayout(False)
        barKar.ResumeLayout(False)
        flBarKar.ResumeLayout(False)
        flBarKar.PerformLayout()
        headerKarantina.ResumeLayout(False)
        headerKarantina.PerformLayout()
        tabKoleksi.ResumeLayout(False)
        barKoleksi.ResumeLayout(False)
        flBarKoleksi.ResumeLayout(False)
        flBarKoleksi.PerformLayout()
        tabInv.ResumeLayout(False)
        CType(gInv, System.ComponentModel.ISupportInitialize).EndInit()
        barInv.ResumeLayout(False)
        flBarInv.ResumeLayout(False)
        flBarInv.PerformLayout()
        tabMaster.ResumeLayout(False)
        CType(gMaster, System.ComponentModel.ISupportInitialize).EndInit()
        barMaster.ResumeLayout(False)
        flBarMaster.ResumeLayout(False)
        flBarMaster.PerformLayout()
        tabLap.ResumeLayout(False)
        CType(gLap, System.ComponentModel.ISupportInitialize).EndInit()
        barLap.ResumeLayout(False)
        flBarLap.ResumeLayout(False)
        flBarLap.PerformLayout()
        tabAudit.ResumeLayout(False)
        CType(gAudit, System.ComponentModel.ISupportInitialize).EndInit()
        barAudit.ResumeLayout(False)
        flBarAudit.ResumeLayout(False)
        flBarAudit.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tabSelector As MaterialSkin.Controls.MaterialTabSelector
    Friend WithEvents tabControl As MaterialSkin.Controls.MaterialTabControl
    Friend WithEvents tabDash As System.Windows.Forms.TabPage
    Friend WithEvents headerMarkas As System.Windows.Forms.Panel
    Friend WithEvents lblJudulMarkas As System.Windows.Forms.Label
    Friend WithEvents lblSubMarkas As System.Windows.Forms.Label
    Friend WithEvents btnSegarDash As System.Windows.Forms.Button
    Friend WithEvents barisKpiDash As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents kKasus As BIKA.KpiCard
    Friend WithEvents kWinrate As BIKA.KpiCard
    Friend WithEvents kUntung As BIKA.KpiCard
    Friend WithEvents tabKarantina As System.Windows.Forms.TabPage
    Friend WithEvents headerKarantina As System.Windows.Forms.Panel
    Friend WithEvents lblJudulKar As System.Windows.Forms.Label
    Friend WithEvents lblSubKar As System.Windows.Forms.Label
    Friend WithEvents barKar As BIKA.GamePanel
    Friend WithEvents flBarKar As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnSegarKar As System.Windows.Forms.Button
    Friend WithEvents btnRehab As System.Windows.Forms.Button
    Friend WithEvents btnSegel As System.Windows.Forms.Button
    Friend WithEvents tblSel As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents tabKoleksi As System.Windows.Forms.TabPage
    Friend WithEvents barKoleksi As BIKA.GamePanel
    Friend WithEvents flBarKoleksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnSegarKoleksi As System.Windows.Forms.Button
    Friend WithEvents lblInfoKoleksi As System.Windows.Forms.Label
    Friend WithEvents papanKoleksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents tabInv As System.Windows.Forms.TabPage
    Friend WithEvents barInv As BIKA.GamePanel
    Friend WithEvents flBarInv As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnSegarInv As System.Windows.Forms.Button
    Friend WithEvents btnLunas As System.Windows.Forms.Button
    Friend WithEvents btnCetakInvoice As System.Windows.Forms.Button
    Friend WithEvents btnCetakSertifikat As System.Windows.Forms.Button
    Friend WithEvents gInv As System.Windows.Forms.DataGridView
    Friend WithEvents tabMaster As System.Windows.Forms.TabPage
    Friend WithEvents barMaster As BIKA.GamePanel
    Friend WithEvents flBarMaster As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents cTabel As System.Windows.Forms.ComboBox
    Friend WithEvents btnMuatMaster As System.Windows.Forms.Button
    Friend WithEvents btnTambahMaster As System.Windows.Forms.Button
    Friend WithEvents btnUbahMaster As System.Windows.Forms.Button
    Friend WithEvents gMaster As System.Windows.Forms.DataGridView
    Friend WithEvents tabLap As System.Windows.Forms.TabPage
    Friend WithEvents barLap As BIKA.GamePanel
    Friend WithEvents flBarLap As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents cLap As System.Windows.Forms.ComboBox
    Friend WithEvents btnTampilLap As System.Windows.Forms.Button
    Friend WithEvents btnEksporLap As System.Windows.Forms.Button
    Friend WithEvents gLap As System.Windows.Forms.DataGridView
    Friend WithEvents tabAudit As System.Windows.Forms.TabPage
    Friend WithEvents barAudit As BIKA.GamePanel
    Friend WithEvents flBarAudit As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnSegarAudit As System.Windows.Forms.Button
    Friend WithEvents gAudit As System.Windows.Forms.DataGridView
    Friend WithEvents tmr As System.Windows.Forms.Timer
End Class
