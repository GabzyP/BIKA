<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class KepalaPanel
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
        Me.components = New System.ComponentModel.Container()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.pnlTopAccent = New System.Windows.Forms.Panel()
        Me.lblPanelTitle = New System.Windows.Forms.Label()
        Me.tabs = New System.Windows.Forms.TabControl()
        Me.tabDashboard = New System.Windows.Forms.TabPage()
        Me.pnlDashboard = New System.Windows.Forms.Panel()
        Me.chart = New LiveChartsCore.SkiaSharpView.WinForms.CartesianChart()
        Me.lblKpi = New System.Windows.Forms.Label()
        Me.pnlBarDash = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnDashRefresh = New ReaLTaiizor.Controls.CyberButton()
        Me.tabMisi = New System.Windows.Forms.TabPage()
        Me.tabLogistik = New System.Windows.Forms.TabPage()
        Me.tabKarantina = New System.Windows.Forms.TabPage()
        Me.pnlKarantina = New System.Windows.Forms.Panel()
        Me.splitKarantina = New System.Windows.Forms.SplitContainer()
        Me.gKarantina = New System.Windows.Forms.DataGridView()
        Me.gKoleksi = New System.Windows.Forms.DataGridView()
        Me.flSel = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlBarKarantina = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnKarRefresh = New ReaLTaiizor.Controls.CyberButton()
        Me.btnRehab = New ReaLTaiizor.Controls.CyberButton()
        Me.btnSegel = New ReaLTaiizor.Controls.CyberButton()
        Me.tabPembayaran = New System.Windows.Forms.TabPage()
        Me.pnlPembayaran = New System.Windows.Forms.Panel()
        Me.gInv = New System.Windows.Forms.DataGridView()
        Me.pnlBarInv = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnInvRefresh = New ReaLTaiizor.Controls.CyberButton()
        Me.btnLunas = New ReaLTaiizor.Controls.CyberButton()
        Me.btnCetakInv = New ReaLTaiizor.Controls.CyberButton()
        Me.btnCetakSert = New ReaLTaiizor.Controls.CyberButton()
        Me.tabMaster = New System.Windows.Forms.TabPage()
        Me.pnlMaster = New System.Windows.Forms.Panel()
        Me.gMaster = New System.Windows.Forms.DataGridView()
        Me.pnlBarMaster = New System.Windows.Forms.FlowLayoutPanel()
        Me.cTabel = New System.Windows.Forms.ComboBox()
        Me.btnMasterMuat = New ReaLTaiizor.Controls.CyberButton()
        Me.btnMasterTambah = New ReaLTaiizor.Controls.CyberButton()
        Me.btnMasterUbah = New ReaLTaiizor.Controls.CyberButton()
        Me.tabLaporan = New System.Windows.Forms.TabPage()
        Me.pnlLaporan = New System.Windows.Forms.Panel()
        Me.gLap = New System.Windows.Forms.DataGridView()
        Me.pnlBarLap = New System.Windows.Forms.FlowLayoutPanel()
        Me.cLap = New System.Windows.Forms.ComboBox()
        Me.btnLapTampil = New ReaLTaiizor.Controls.CyberButton()
        Me.btnLapEkspor = New ReaLTaiizor.Controls.CyberButton()
        Me.tabAudit = New System.Windows.Forms.TabPage()
        Me.pnlAudit = New System.Windows.Forms.Panel()
        Me.gAudit = New System.Windows.Forms.DataGridView()
        Me.pnlBarAudit = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnAuditRefresh = New ReaLTaiizor.Controls.CyberButton()
        Me.tmr = New System.Windows.Forms.Timer(Me.components)
        Me.pnlTop.SuspendLayout()
        Me.tabs.SuspendLayout()
        Me.tabDashboard.SuspendLayout()
        Me.pnlDashboard.SuspendLayout()
        Me.pnlBarDash.SuspendLayout()
        Me.tabKarantina.SuspendLayout()
        Me.pnlKarantina.SuspendLayout()
        CType(Me.splitKarantina, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.splitKarantina.Panel1.SuspendLayout()
        Me.splitKarantina.Panel2.SuspendLayout()
        Me.splitKarantina.SuspendLayout()
        CType(Me.gKarantina, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gKoleksi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBarKarantina.SuspendLayout()
        Me.tabPembayaran.SuspendLayout()
        Me.pnlPembayaran.SuspendLayout()
        CType(Me.gInv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBarInv.SuspendLayout()
        Me.tabMaster.SuspendLayout()
        Me.pnlMaster.SuspendLayout()
        CType(Me.gMaster, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBarMaster.SuspendLayout()
        Me.tabLaporan.SuspendLayout()
        Me.pnlLaporan.SuspendLayout()
        CType(Me.gLap, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBarLap.SuspendLayout()
        Me.tabAudit.SuspendLayout()
        Me.pnlAudit.SuspendLayout()
        CType(Me.gAudit, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBarAudit.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlTop.Controls.Add(Me.lblPanelTitle)
        Me.pnlTop.Controls.Add(Me.pnlTopAccent)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(1180, 44)
        Me.pnlTop.TabIndex = 0
        '
        'pnlTopAccent
        '
        Me.pnlTopAccent.BackColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pnlTopAccent.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlTopAccent.Location = New System.Drawing.Point(0, 42)
        Me.pnlTopAccent.Name = "pnlTopAccent"
        Me.pnlTopAccent.Size = New System.Drawing.Size(1180, 2)
        Me.pnlTopAccent.TabIndex = 0
        '
        'lblPanelTitle
        '
        Me.lblPanelTitle.AutoSize = True
        Me.lblPanelTitle.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblPanelTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.lblPanelTitle.Location = New System.Drawing.Point(16, 10)
        Me.lblPanelTitle.Name = "lblPanelTitle"
        Me.lblPanelTitle.Size = New System.Drawing.Size(220, 25)
        Me.lblPanelTitle.TabIndex = 1
        Me.lblPanelTitle.Text = "PANEL KEPALA BIRO"
        '
        'tabs
        '
        Me.tabs.Controls.Add(Me.tabDashboard)
        Me.tabs.Controls.Add(Me.tabMisi)
        Me.tabs.Controls.Add(Me.tabLogistik)
        Me.tabs.Controls.Add(Me.tabKarantina)
        Me.tabs.Controls.Add(Me.tabPembayaran)
        Me.tabs.Controls.Add(Me.tabMaster)
        Me.tabs.Controls.Add(Me.tabLaporan)
        Me.tabs.Controls.Add(Me.tabAudit)
        Me.tabs.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabs.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed
        Me.tabs.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tabs.ItemSize = New System.Drawing.Size(145, 32)
        Me.tabs.Location = New System.Drawing.Point(0, 44)
        Me.tabs.Name = "tabs"
        Me.tabs.Padding = New System.Drawing.Point(10, 6)
        Me.tabs.SelectedIndex = 0
        Me.tabs.Size = New System.Drawing.Size(1180, 556)
        Me.tabs.TabIndex = 1
        '
        'tabDashboard
        '
        Me.tabDashboard.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.tabDashboard.Controls.Add(Me.pnlDashboard)
        Me.tabDashboard.Name = "tabDashboard"
        Me.tabDashboard.Text = "Dashboard"
        '
        'pnlDashboard
        '
        Me.pnlDashboard.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlDashboard.Controls.Add(Me.chart)
        Me.pnlDashboard.Controls.Add(Me.lblKpi)
        Me.pnlDashboard.Controls.Add(Me.pnlBarDash)
        Me.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDashboard.Name = "pnlDashboard"
        Me.pnlDashboard.Padding = New System.Windows.Forms.Padding(10)
        '
        'chart
        '
        Me.chart.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.chart.Dock = System.Windows.Forms.DockStyle.Fill
        Me.chart.Location = New System.Drawing.Point(10, 200)
        Me.chart.Name = "chart"
        Me.chart.Size = New System.Drawing.Size(1152, 310)
        Me.chart.TabIndex = 2
        '
        'lblKpi
        '
        Me.lblKpi.BackColor = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.lblKpi.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblKpi.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblKpi.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.lblKpi.Location = New System.Drawing.Point(10, 56)
        Me.lblKpi.Name = "lblKpi"
        Me.lblKpi.Padding = New System.Windows.Forms.Padding(12)
        Me.lblKpi.Size = New System.Drawing.Size(1152, 130)
        Me.lblKpi.TabIndex = 1
        Me.lblKpi.Text = "Memuat ringkasan..."
        '
        'pnlBarDash
        '
        Me.pnlBarDash.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlBarDash.Controls.Add(Me.btnDashRefresh)
        Me.pnlBarDash.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlBarDash.Location = New System.Drawing.Point(10, 10)
        Me.pnlBarDash.Name = "pnlBarDash"
        Me.pnlBarDash.Padding = New System.Windows.Forms.Padding(4)
        Me.pnlBarDash.Size = New System.Drawing.Size(1152, 46)
        Me.pnlBarDash.TabIndex = 0
        '
        'btnDashRefresh
        '
        Me.btnDashRefresh.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnDashRefresh.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnDashRefresh.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnDashRefresh.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnDashRefresh.ColorPen_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnDashRefresh.ColorPen_2 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnDashRefresh.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDashRefresh.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnDashRefresh.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDashRefresh.Name = "btnDashRefresh"
        Me.btnDashRefresh.Rounding = True
        Me.btnDashRefresh.RoundingInt = 6
        Me.btnDashRefresh.Size = New System.Drawing.Size(120, 34)
        Me.btnDashRefresh.TabIndex = 0
        Me.btnDashRefresh.TextButton = "SEGARKAN"
        '
        'tabMisi
        '
        Me.tabMisi.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.tabMisi.Name = "tabMisi"
        Me.tabMisi.Text = "Misi (Operator)"
        '
        'tabLogistik
        '
        Me.tabLogistik.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.tabLogistik.Name = "tabLogistik"
        Me.tabLogistik.Text = "Logistik"
        '
        'tabKarantina
        '
        Me.tabKarantina.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.tabKarantina.Controls.Add(Me.pnlKarantina)
        Me.tabKarantina.Name = "tabKarantina"
        Me.tabKarantina.Text = "Karantina & Koleksi"
        '
        'pnlKarantina
        '
        Me.pnlKarantina.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlKarantina.Controls.Add(Me.splitKarantina)
        Me.pnlKarantina.Controls.Add(Me.flSel)
        Me.pnlKarantina.Controls.Add(Me.pnlBarKarantina)
        Me.pnlKarantina.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKarantina.Name = "pnlKarantina"
        Me.pnlKarantina.Padding = New System.Windows.Forms.Padding(10)
        '
        'splitKarantina
        '
        Me.splitKarantina.BackColor = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.splitKarantina.Dock = System.Windows.Forms.DockStyle.Fill
        Me.splitKarantina.Location = New System.Drawing.Point(10, 266)
        Me.splitKarantina.Name = "splitKarantina"
        Me.splitKarantina.Orientation = System.Windows.Forms.Orientation.Horizontal
        Me.splitKarantina.Panel1.Controls.Add(Me.gKarantina)
        Me.splitKarantina.Panel2.Controls.Add(Me.gKoleksi)
        Me.splitKarantina.Size = New System.Drawing.Size(1152, 244)
        Me.splitKarantina.SplitterDistance = 120
        Me.splitKarantina.TabIndex = 2
        '
        'gKarantina
        '
        Me.gKarantina.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gKarantina.Name = "gKarantina"
        Me.gKarantina.TabIndex = 0
        '
        'gKoleksi
        '
        Me.gKoleksi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gKoleksi.Name = "gKoleksi"
        Me.gKoleksi.TabIndex = 0
        '
        'flSel
        '
        Me.flSel.AutoScroll = True
        Me.flSel.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.flSel.Dock = System.Windows.Forms.DockStyle.Top
        Me.flSel.Location = New System.Drawing.Point(10, 56)
        Me.flSel.Name = "flSel"
        Me.flSel.Padding = New System.Windows.Forms.Padding(6)
        Me.flSel.Size = New System.Drawing.Size(1152, 210)
        Me.flSel.TabIndex = 1
        '
        'pnlBarKarantina
        '
        Me.pnlBarKarantina.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlBarKarantina.Controls.Add(Me.btnKarRefresh)
        Me.pnlBarKarantina.Controls.Add(Me.btnRehab)
        Me.pnlBarKarantina.Controls.Add(Me.btnSegel)
        Me.pnlBarKarantina.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlBarKarantina.Location = New System.Drawing.Point(10, 10)
        Me.pnlBarKarantina.Name = "pnlBarKarantina"
        Me.pnlBarKarantina.Padding = New System.Windows.Forms.Padding(4)
        Me.pnlBarKarantina.Size = New System.Drawing.Size(1152, 46)
        Me.pnlBarKarantina.TabIndex = 0
        '
        'btnKarRefresh
        '
        Me.btnKarRefresh.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnKarRefresh.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnKarRefresh.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnKarRefresh.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnKarRefresh.ColorPen_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnKarRefresh.ColorPen_2 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnKarRefresh.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnKarRefresh.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnKarRefresh.Margin = New System.Windows.Forms.Padding(4)
        Me.btnKarRefresh.Name = "btnKarRefresh"
        Me.btnKarRefresh.Rounding = True
        Me.btnKarRefresh.RoundingInt = 6
        Me.btnKarRefresh.Size = New System.Drawing.Size(120, 34)
        Me.btnKarRefresh.TabIndex = 0
        Me.btnKarRefresh.TextButton = "SEGARKAN"
        '
        'btnRehab
        '
        Me.btnRehab.ColorBackground = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnRehab.ColorBackground_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnRehab.ColorBackground_2 = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.btnRehab.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnRehab.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnRehab.ForeColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.btnRehab.Margin = New System.Windows.Forms.Padding(4)
        Me.btnRehab.Name = "btnRehab"
        Me.btnRehab.Rounding = True
        Me.btnRehab.RoundingInt = 6
        Me.btnRehab.Size = New System.Drawing.Size(170, 34)
        Me.btnRehab.TabIndex = 1
        Me.btnRehab.TextButton = "MULAI REHABILITASI"
        '
        'btnSegel
        '
        Me.btnSegel.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnSegel.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnSegel.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnSegel.ColorBackground_Pen = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnSegel.ColorPen_1 = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnSegel.ColorPen_2 = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnSegel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSegel.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnSegel.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSegel.Name = "btnSegel"
        Me.btnSegel.Rounding = True
        Me.btnSegel.RoundingInt = 6
        Me.btnSegel.Size = New System.Drawing.Size(175, 34)
        Me.btnSegel.TabIndex = 2
        Me.btnSegel.TextButton = "PERBARUI SEGEL SEL"
        '
        'tabPembayaran
        '
        Me.tabPembayaran.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.tabPembayaran.Controls.Add(Me.pnlPembayaran)
        Me.tabPembayaran.Name = "tabPembayaran"
        Me.tabPembayaran.Text = "Pembayaran & Invoice"
        '
        'pnlPembayaran
        '
        Me.pnlPembayaran.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlPembayaran.Controls.Add(Me.gInv)
        Me.pnlPembayaran.Controls.Add(Me.pnlBarInv)
        Me.pnlPembayaran.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPembayaran.Name = "pnlPembayaran"
        Me.pnlPembayaran.Padding = New System.Windows.Forms.Padding(10)
        '
        'gInv
        '
        Me.gInv.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gInv.Name = "gInv"
        Me.gInv.TabIndex = 1
        '
        'pnlBarInv
        '
        Me.pnlBarInv.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlBarInv.Controls.Add(Me.btnInvRefresh)
        Me.pnlBarInv.Controls.Add(Me.btnLunas)
        Me.pnlBarInv.Controls.Add(Me.btnCetakInv)
        Me.pnlBarInv.Controls.Add(Me.btnCetakSert)
        Me.pnlBarInv.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlBarInv.Location = New System.Drawing.Point(10, 10)
        Me.pnlBarInv.Name = "pnlBarInv"
        Me.pnlBarInv.Padding = New System.Windows.Forms.Padding(4)
        Me.pnlBarInv.Size = New System.Drawing.Size(1152, 46)
        Me.pnlBarInv.TabIndex = 0
        '
        'btnInvRefresh
        '
        Me.btnInvRefresh.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnInvRefresh.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnInvRefresh.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnInvRefresh.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnInvRefresh.ColorPen_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnInvRefresh.ColorPen_2 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnInvRefresh.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnInvRefresh.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnInvRefresh.Margin = New System.Windows.Forms.Padding(4)
        Me.btnInvRefresh.Name = "btnInvRefresh"
        Me.btnInvRefresh.Rounding = True
        Me.btnInvRefresh.RoundingInt = 6
        Me.btnInvRefresh.Size = New System.Drawing.Size(120, 34)
        Me.btnInvRefresh.TabIndex = 0
        Me.btnInvRefresh.TextButton = "SEGARKAN"
        '
        'btnLunas
        '
        Me.btnLunas.ColorBackground = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnLunas.ColorBackground_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnLunas.ColorBackground_2 = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.btnLunas.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnLunas.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnLunas.ForeColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.btnLunas.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLunas.Name = "btnLunas"
        Me.btnLunas.Rounding = True
        Me.btnLunas.RoundingInt = 6
        Me.btnLunas.Size = New System.Drawing.Size(130, 34)
        Me.btnLunas.TabIndex = 1
        Me.btnLunas.TextButton = "BAYAR LUNAS"
        '
        'btnCetakInv
        '
        Me.btnCetakInv.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnCetakInv.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnCetakInv.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnCetakInv.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnCetakInv.ColorPen_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnCetakInv.ColorPen_2 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnCetakInv.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnCetakInv.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnCetakInv.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCetakInv.Name = "btnCetakInv"
        Me.btnCetakInv.Rounding = True
        Me.btnCetakInv.RoundingInt = 6
        Me.btnCetakInv.Size = New System.Drawing.Size(170, 34)
        Me.btnCetakInv.TabIndex = 2
        Me.btnCetakInv.TextButton = "CETAK INVOICE (PDF)"
        '
        'btnCetakSert
        '
        Me.btnCetakSert.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnCetakSert.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnCetakSert.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnCetakSert.ColorBackground_Pen = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnCetakSert.ColorPen_1 = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnCetakSert.ColorPen_2 = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnCetakSert.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnCetakSert.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnCetakSert.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCetakSert.Name = "btnCetakSert"
        Me.btnCetakSert.Rounding = True
        Me.btnCetakSert.RoundingInt = 6
        Me.btnCetakSert.Size = New System.Drawing.Size(190, 34)
        Me.btnCetakSert.TabIndex = 3
        Me.btnCetakSert.TextButton = "CETAK SERTIFIKAT (PDF)"
        '
        'tabMaster
        '
        Me.tabMaster.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.tabMaster.Controls.Add(Me.pnlMaster)
        Me.tabMaster.Name = "tabMaster"
        Me.tabMaster.Text = "Master Data & Tarif"
        '
        'pnlMaster
        '
        Me.pnlMaster.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlMaster.Controls.Add(Me.gMaster)
        Me.pnlMaster.Controls.Add(Me.pnlBarMaster)
        Me.pnlMaster.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMaster.Name = "pnlMaster"
        Me.pnlMaster.Padding = New System.Windows.Forms.Padding(10)
        '
        'gMaster
        '
        Me.gMaster.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gMaster.Name = "gMaster"
        Me.gMaster.TabIndex = 1
        '
        'pnlBarMaster
        '
        Me.pnlBarMaster.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlBarMaster.Controls.Add(Me.cTabel)
        Me.pnlBarMaster.Controls.Add(Me.btnMasterMuat)
        Me.pnlBarMaster.Controls.Add(Me.btnMasterTambah)
        Me.pnlBarMaster.Controls.Add(Me.btnMasterUbah)
        Me.pnlBarMaster.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlBarMaster.Location = New System.Drawing.Point(10, 10)
        Me.pnlBarMaster.Name = "pnlBarMaster"
        Me.pnlBarMaster.Padding = New System.Windows.Forms.Padding(4)
        Me.pnlBarMaster.Size = New System.Drawing.Size(1152, 46)
        Me.pnlBarMaster.TabIndex = 0
        '
        'cTabel
        '
        Me.cTabel.BackColor = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.cTabel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cTabel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cTabel.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cTabel.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.cTabel.Margin = New System.Windows.Forms.Padding(4, 6, 8, 4)
        Me.cTabel.Name = "cTabel"
        Me.cTabel.Size = New System.Drawing.Size(260, 25)
        Me.cTabel.TabIndex = 0
        '
        'btnMasterMuat
        '
        Me.btnMasterMuat.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnMasterMuat.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnMasterMuat.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnMasterMuat.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnMasterMuat.ColorPen_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnMasterMuat.ColorPen_2 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnMasterMuat.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnMasterMuat.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnMasterMuat.Margin = New System.Windows.Forms.Padding(4)
        Me.btnMasterMuat.Name = "btnMasterMuat"
        Me.btnMasterMuat.Rounding = True
        Me.btnMasterMuat.RoundingInt = 6
        Me.btnMasterMuat.Size = New System.Drawing.Size(100, 34)
        Me.btnMasterMuat.TabIndex = 1
        Me.btnMasterMuat.TextButton = "MUAT"
        '
        'btnMasterTambah
        '
        Me.btnMasterTambah.ColorBackground = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnMasterTambah.ColorBackground_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnMasterTambah.ColorBackground_2 = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.btnMasterTambah.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnMasterTambah.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnMasterTambah.ForeColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.btnMasterTambah.Margin = New System.Windows.Forms.Padding(4)
        Me.btnMasterTambah.Name = "btnMasterTambah"
        Me.btnMasterTambah.Rounding = True
        Me.btnMasterTambah.RoundingInt = 6
        Me.btnMasterTambah.Size = New System.Drawing.Size(110, 34)
        Me.btnMasterTambah.TabIndex = 2
        Me.btnMasterTambah.TextButton = "TAMBAH"
        '
        'btnMasterUbah
        '
        Me.btnMasterUbah.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnMasterUbah.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnMasterUbah.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnMasterUbah.ColorBackground_Pen = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnMasterUbah.ColorPen_1 = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnMasterUbah.ColorPen_2 = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnMasterUbah.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnMasterUbah.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnMasterUbah.Margin = New System.Windows.Forms.Padding(4)
        Me.btnMasterUbah.Name = "btnMasterUbah"
        Me.btnMasterUbah.Rounding = True
        Me.btnMasterUbah.RoundingInt = 6
        Me.btnMasterUbah.Size = New System.Drawing.Size(100, 34)
        Me.btnMasterUbah.TabIndex = 3
        Me.btnMasterUbah.TextButton = "UBAH"
        '
        'tabLaporan
        '
        Me.tabLaporan.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.tabLaporan.Controls.Add(Me.pnlLaporan)
        Me.tabLaporan.Name = "tabLaporan"
        Me.tabLaporan.Text = "Laporan"
        '
        'pnlLaporan
        '
        Me.pnlLaporan.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlLaporan.Controls.Add(Me.gLap)
        Me.pnlLaporan.Controls.Add(Me.pnlBarLap)
        Me.pnlLaporan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlLaporan.Name = "pnlLaporan"
        Me.pnlLaporan.Padding = New System.Windows.Forms.Padding(10)
        '
        'gLap
        '
        Me.gLap.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gLap.Name = "gLap"
        Me.gLap.TabIndex = 1
        '
        'pnlBarLap
        '
        Me.pnlBarLap.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlBarLap.Controls.Add(Me.cLap)
        Me.pnlBarLap.Controls.Add(Me.btnLapTampil)
        Me.pnlBarLap.Controls.Add(Me.btnLapEkspor)
        Me.pnlBarLap.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlBarLap.Location = New System.Drawing.Point(10, 10)
        Me.pnlBarLap.Name = "pnlBarLap"
        Me.pnlBarLap.Padding = New System.Windows.Forms.Padding(4)
        Me.pnlBarLap.Size = New System.Drawing.Size(1152, 46)
        Me.pnlBarLap.TabIndex = 0
        '
        'cLap
        '
        Me.cLap.BackColor = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.cLap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cLap.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cLap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cLap.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.cLap.Margin = New System.Windows.Forms.Padding(4, 6, 8, 4)
        Me.cLap.Name = "cLap"
        Me.cLap.Size = New System.Drawing.Size(280, 25)
        Me.cLap.TabIndex = 0
        '
        'btnLapTampil
        '
        Me.btnLapTampil.ColorBackground = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnLapTampil.ColorBackground_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnLapTampil.ColorBackground_2 = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.btnLapTampil.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnLapTampil.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnLapTampil.ForeColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.btnLapTampil.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLapTampil.Name = "btnLapTampil"
        Me.btnLapTampil.Rounding = True
        Me.btnLapTampil.RoundingInt = 6
        Me.btnLapTampil.Size = New System.Drawing.Size(120, 34)
        Me.btnLapTampil.TabIndex = 1
        Me.btnLapTampil.TextButton = "TAMPILKAN"
        '
        'btnLapEkspor
        '
        Me.btnLapEkspor.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnLapEkspor.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnLapEkspor.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnLapEkspor.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnLapEkspor.ColorPen_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnLapEkspor.ColorPen_2 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnLapEkspor.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnLapEkspor.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnLapEkspor.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLapEkspor.Name = "btnLapEkspor"
        Me.btnLapEkspor.Rounding = True
        Me.btnLapEkspor.RoundingInt = 6
        Me.btnLapEkspor.Size = New System.Drawing.Size(120, 34)
        Me.btnLapEkspor.TabIndex = 2
        Me.btnLapEkspor.TextButton = "EKSPOR CSV"
        '
        'tabAudit
        '
        Me.tabAudit.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.tabAudit.Controls.Add(Me.pnlAudit)
        Me.tabAudit.Name = "tabAudit"
        Me.tabAudit.Text = "Audit"
        '
        'pnlAudit
        '
        Me.pnlAudit.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlAudit.Controls.Add(Me.gAudit)
        Me.pnlAudit.Controls.Add(Me.pnlBarAudit)
        Me.pnlAudit.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlAudit.Name = "pnlAudit"
        Me.pnlAudit.Padding = New System.Windows.Forms.Padding(10)
        '
        'gAudit
        '
        Me.gAudit.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gAudit.Name = "gAudit"
        Me.gAudit.TabIndex = 1
        '
        'pnlBarAudit
        '
        Me.pnlBarAudit.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlBarAudit.Controls.Add(Me.btnAuditRefresh)
        Me.pnlBarAudit.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlBarAudit.Location = New System.Drawing.Point(10, 10)
        Me.pnlBarAudit.Name = "pnlBarAudit"
        Me.pnlBarAudit.Padding = New System.Windows.Forms.Padding(4)
        Me.pnlBarAudit.Size = New System.Drawing.Size(1152, 46)
        Me.pnlBarAudit.TabIndex = 0
        '
        'btnAuditRefresh
        '
        Me.btnAuditRefresh.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnAuditRefresh.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnAuditRefresh.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnAuditRefresh.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnAuditRefresh.ColorPen_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnAuditRefresh.ColorPen_2 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnAuditRefresh.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnAuditRefresh.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnAuditRefresh.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAuditRefresh.Name = "btnAuditRefresh"
        Me.btnAuditRefresh.Rounding = True
        Me.btnAuditRefresh.RoundingInt = 6
        Me.btnAuditRefresh.Size = New System.Drawing.Size(120, 34)
        Me.btnAuditRefresh.TabIndex = 0
        Me.btnAuditRefresh.TextButton = "SEGARKAN"
        '
        'tmr
        '
        Me.tmr.Interval = 10000
        '
        'KepalaPanel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.Controls.Add(Me.tabs)
        Me.Controls.Add(Me.pnlTop)
        Me.Name = "KepalaPanel"
        Me.Size = New System.Drawing.Size(900, 540)
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.tabs.ResumeLayout(False)
        Me.tabDashboard.ResumeLayout(False)
        Me.pnlDashboard.ResumeLayout(False)
        Me.pnlBarDash.ResumeLayout(False)
        Me.tabKarantina.ResumeLayout(False)
        Me.pnlKarantina.ResumeLayout(False)
        Me.splitKarantina.Panel1.ResumeLayout(False)
        Me.splitKarantina.Panel2.ResumeLayout(False)
        CType(Me.splitKarantina, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitKarantina.ResumeLayout(False)
        CType(Me.gKarantina, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gKoleksi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBarKarantina.ResumeLayout(False)
        Me.tabPembayaran.ResumeLayout(False)
        Me.pnlPembayaran.ResumeLayout(False)
        CType(Me.gInv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBarInv.ResumeLayout(False)
        Me.tabMaster.ResumeLayout(False)
        Me.pnlMaster.ResumeLayout(False)
        CType(Me.gMaster, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBarMaster.ResumeLayout(False)
        Me.tabLaporan.ResumeLayout(False)
        Me.pnlLaporan.ResumeLayout(False)
        CType(Me.gLap, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBarLap.ResumeLayout(False)
        Me.tabAudit.ResumeLayout(False)
        Me.pnlAudit.ResumeLayout(False)
        CType(Me.gAudit, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBarAudit.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents pnlTopAccent As System.Windows.Forms.Panel
    Friend WithEvents lblPanelTitle As System.Windows.Forms.Label
    Friend WithEvents tabs As System.Windows.Forms.TabControl
    Friend WithEvents tabDashboard As System.Windows.Forms.TabPage
    Friend WithEvents pnlDashboard As System.Windows.Forms.Panel
    Friend WithEvents chart As LiveChartsCore.SkiaSharpView.WinForms.CartesianChart
    Friend WithEvents lblKpi As System.Windows.Forms.Label
    Friend WithEvents pnlBarDash As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnDashRefresh As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents tabMisi As System.Windows.Forms.TabPage
    Friend WithEvents tabLogistik As System.Windows.Forms.TabPage
    Friend WithEvents tabKarantina As System.Windows.Forms.TabPage
    Friend WithEvents pnlKarantina As System.Windows.Forms.Panel
    Friend WithEvents splitKarantina As System.Windows.Forms.SplitContainer
    Friend WithEvents gKarantina As System.Windows.Forms.DataGridView
    Friend WithEvents gKoleksi As System.Windows.Forms.DataGridView
    Friend WithEvents flSel As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents pnlBarKarantina As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnKarRefresh As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnRehab As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnSegel As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents tabPembayaran As System.Windows.Forms.TabPage
    Friend WithEvents pnlPembayaran As System.Windows.Forms.Panel
    Friend WithEvents gInv As System.Windows.Forms.DataGridView
    Friend WithEvents pnlBarInv As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnInvRefresh As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnLunas As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnCetakInv As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnCetakSert As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents tabMaster As System.Windows.Forms.TabPage
    Friend WithEvents pnlMaster As System.Windows.Forms.Panel
    Friend WithEvents gMaster As System.Windows.Forms.DataGridView
    Friend WithEvents pnlBarMaster As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents cTabel As System.Windows.Forms.ComboBox
    Friend WithEvents btnMasterMuat As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnMasterTambah As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnMasterUbah As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents tabLaporan As System.Windows.Forms.TabPage
    Friend WithEvents pnlLaporan As System.Windows.Forms.Panel
    Friend WithEvents gLap As System.Windows.Forms.DataGridView
    Friend WithEvents pnlBarLap As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents cLap As System.Windows.Forms.ComboBox
    Friend WithEvents btnLapTampil As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnLapEkspor As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents tabAudit As System.Windows.Forms.TabPage
    Friend WithEvents pnlAudit As System.Windows.Forms.Panel
    Friend WithEvents gAudit As System.Windows.Forms.DataGridView
    Friend WithEvents pnlBarAudit As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnAuditRefresh As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents tmr As System.Windows.Forms.Timer
End Class
