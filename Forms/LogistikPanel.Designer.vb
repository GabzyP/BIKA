<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LogistikPanel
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
        pnlTop = New Panel()
        lblPanelTitle = New Label()
        pnlTopAccent = New Panel()
        tabMain = New TabControl()
        tabPermintaan = New TabPage()
        pnlPermintaan = New Panel()
        gReq = New DataGridView()
        pnlBarReq = New FlowLayoutPanel()
        btnRefresh = New ReaLTaiizor.Controls.CyberButton()
        btnSerahkan = New ReaLTaiizor.Controls.CyberButton()
        tabStok = New TabPage()
        pnlStok = New Panel()
        gStok = New DataGridView()
        pnlBarStok = New FlowLayoutPanel()
        btnStokMasuk = New ReaLTaiizor.Controls.CyberButton()
        btnKoreksi = New ReaLTaiizor.Controls.CyberButton()
        lblInfo = New Label()
        tabMutasi = New TabPage()
        pnlMutasi = New Panel()
        gMut = New DataGridView()
        pnlBarMut = New FlowLayoutPanel()
        btnEkspor = New ReaLTaiizor.Controls.CyberButton()
        pnlTop.SuspendLayout()
        tabMain.SuspendLayout()
        tabPermintaan.SuspendLayout()
        pnlPermintaan.SuspendLayout()
        CType(gReq, ComponentModel.ISupportInitialize).BeginInit()
        pnlBarReq.SuspendLayout()
        tabStok.SuspendLayout()
        pnlStok.SuspendLayout()
        CType(gStok, ComponentModel.ISupportInitialize).BeginInit()
        pnlBarStok.SuspendLayout()
        tabMutasi.SuspendLayout()
        pnlMutasi.SuspendLayout()
        CType(gMut, ComponentModel.ISupportInitialize).BeginInit()
        pnlBarMut.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlTop
        ' 
        pnlTop.BackColor = Color.FromArgb(CByte(24), CByte(32), CByte(42))
        pnlTop.Controls.Add(lblPanelTitle)
        pnlTop.Controls.Add(pnlTopAccent)
        pnlTop.Dock = DockStyle.Top
        pnlTop.Location = New Point(0, 0)
        pnlTop.Margin = New Padding(3, 4, 3, 4)
        pnlTop.Name = "pnlTop"
        pnlTop.Size = New Size(1289, 59)
        pnlTop.TabIndex = 0
        ' 
        ' lblPanelTitle
        ' 
        lblPanelTitle.AutoSize = True
        lblPanelTitle.Font = New Font("Segoe UI", 13F, FontStyle.Bold)
        lblPanelTitle.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        lblPanelTitle.Location = New Point(18, 13)
        lblPanelTitle.Name = "lblPanelTitle"
        lblPanelTitle.Size = New Size(183, 30)
        lblPanelTitle.TabIndex = 1
        lblPanelTitle.Text = "PANEL LOGISTIK"
        ' 
        ' pnlTopAccent
        ' 
        pnlTopAccent.BackColor = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        pnlTopAccent.Dock = DockStyle.Bottom
        pnlTopAccent.Location = New Point(0, 56)
        pnlTopAccent.Margin = New Padding(3, 4, 3, 4)
        pnlTopAccent.Name = "pnlTopAccent"
        pnlTopAccent.Size = New Size(1289, 3)
        pnlTopAccent.TabIndex = 0
        ' 
        ' tabMain
        ' 
        tabMain.Controls.Add(tabPermintaan)
        tabMain.Controls.Add(tabStok)
        tabMain.Controls.Add(tabMutasi)
        tabMain.Dock = DockStyle.Fill
        tabMain.DrawMode = TabDrawMode.OwnerDrawFixed
        tabMain.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        tabMain.ItemSize = New Size(180, 32)
        tabMain.Location = New Point(0, 59)
        tabMain.Margin = New Padding(3, 4, 3, 4)
        tabMain.Name = "tabMain"
        tabMain.Padding = New Point(16, 6)
        tabMain.SelectedIndex = 0
        tabMain.Size = New Size(1289, 358)
        tabMain.TabIndex = 1
        ' 
        ' tabPermintaan
        ' 
        tabPermintaan.BackColor = Color.FromArgb(CByte(15), CByte(20), CByte(26))
        tabPermintaan.Controls.Add(pnlPermintaan)
        tabPermintaan.Location = New Point(4, 36)
        tabPermintaan.Margin = New Padding(3, 4, 3, 4)
        tabPermintaan.Name = "tabPermintaan"
        tabPermintaan.Size = New Size(1281, 318)
        tabPermintaan.TabIndex = 0
        tabPermintaan.Text = "Permintaan Agen"
        ' 
        ' pnlPermintaan
        ' 
        pnlPermintaan.Controls.Add(gReq)
        pnlPermintaan.Controls.Add(pnlBarReq)
        pnlPermintaan.Dock = DockStyle.Fill
        pnlPermintaan.Location = New Point(0, 0)
        pnlPermintaan.Margin = New Padding(3, 4, 3, 4)
        pnlPermintaan.Name = "pnlPermintaan"
        pnlPermintaan.Padding = New Padding(11, 13, 11, 13)
        pnlPermintaan.Size = New Size(1281, 318)
        pnlPermintaan.TabIndex = 0
        ' 
        ' gReq
        ' 
        gReq.AllowUserToAddRows = False
        gReq.AllowUserToDeleteRows = False
        gReq.BackgroundColor = Color.FromArgb(CByte(24), CByte(32), CByte(42))
        gReq.BorderStyle = BorderStyle.None
        gReq.ColumnHeadersHeight = 29
        gReq.Dock = DockStyle.Fill
        gReq.EnableHeadersVisualStyles = False
        gReq.Location = New Point(11, 77)
        gReq.Margin = New Padding(3, 4, 3, 4)
        gReq.MultiSelect = False
        gReq.Name = "gReq"
        gReq.ReadOnly = True
        gReq.RowHeadersVisible = False
        gReq.RowHeadersWidth = 51
        gReq.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gReq.Size = New Size(1259, 228)
        gReq.TabIndex = 0
        ' 
        ' pnlBarReq
        ' 
        pnlBarReq.AutoSize = True
        pnlBarReq.Controls.Add(btnRefresh)
        pnlBarReq.Controls.Add(btnSerahkan)
        pnlBarReq.Dock = DockStyle.Top
        pnlBarReq.Location = New Point(11, 13)
        pnlBarReq.Margin = New Padding(3, 4, 3, 4)
        pnlBarReq.Name = "pnlBarReq"
        pnlBarReq.Padding = New Padding(0, 8, 0, 8)
        pnlBarReq.Size = New Size(1259, 64)
        pnlBarReq.TabIndex = 1
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Alpha = 255
        btnRefresh.BackColor = Color.Transparent
        btnRefresh.Background = True
        btnRefresh.Background_WidthPen = 1F
        btnRefresh.BackgroundPen = True
        btnRefresh.ColorBackground = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        btnRefresh.ColorBackground_1 = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        btnRefresh.ColorBackground_2 = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        btnRefresh.ColorBackground_Pen = Color.FromArgb(CByte(48), CByte(63), CByte(80))
        btnRefresh.ColorLighting = Color.FromArgb(CByte(48), CByte(63), CByte(80))
        btnRefresh.ColorPen_1 = Color.FromArgb(CByte(48), CByte(63), CByte(80))
        btnRefresh.ColorPen_2 = Color.FromArgb(CByte(48), CByte(63), CByte(80))
        btnRefresh.Cursor = Cursors.Hand
        btnRefresh.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom
        btnRefresh.Effect_1 = False
        btnRefresh.Effect_1_ColorBackground = Color.FromArgb(CByte(29), CByte(200), CByte(238))
        btnRefresh.Effect_1_Transparency = 25
        btnRefresh.Effect_2 = False
        btnRefresh.Effect_2_ColorBackground = Color.White
        btnRefresh.Effect_2_Transparency = 20
        btnRefresh.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        btnRefresh.Lighting = False
        btnRefresh.LinearGradient_Background = False
        btnRefresh.LinearGradientPen = False
        btnRefresh.Location = New Point(0, 8)
        btnRefresh.Margin = New Padding(0, 0, 9, 0)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.PenWidth = 1
        btnRefresh.Rounding = True
        btnRefresh.RoundingInt = 6
        btnRefresh.Size = New Size(126, 48)
        btnRefresh.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        btnRefresh.TabIndex = 0
        btnRefresh.Tag = "Cyber"
        btnRefresh.TextButton = "SEGARKAN"
        btnRefresh.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        btnRefresh.Timer_Effect_1 = 5
        btnRefresh.Timer_RGB = 300
        ' 
        ' btnSerahkan
        ' 
        btnSerahkan.Alpha = 255
        btnSerahkan.BackColor = Color.Transparent
        btnSerahkan.Background = True
        btnSerahkan.Background_WidthPen = 1F
        btnSerahkan.BackgroundPen = False
        btnSerahkan.ColorBackground = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        btnSerahkan.ColorBackground_1 = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        btnSerahkan.ColorBackground_2 = Color.FromArgb(CByte(13), CByte(148), CByte(136))
        btnSerahkan.ColorBackground_Pen = Color.FromArgb(CByte(48), CByte(63), CByte(80))
        btnSerahkan.ColorLighting = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        btnSerahkan.ColorPen_1 = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        btnSerahkan.ColorPen_2 = Color.FromArgb(CByte(13), CByte(148), CByte(136))
        btnSerahkan.Cursor = Cursors.Hand
        btnSerahkan.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom
        btnSerahkan.Effect_1 = False
        btnSerahkan.Effect_1_ColorBackground = Color.FromArgb(CByte(29), CByte(200), CByte(238))
        btnSerahkan.Effect_1_Transparency = 25
        btnSerahkan.Effect_2 = False
        btnSerahkan.Effect_2_ColorBackground = Color.White
        btnSerahkan.Effect_2_Transparency = 20
        btnSerahkan.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnSerahkan.ForeColor = Color.FromArgb(CByte(15), CByte(20), CByte(26))
        btnSerahkan.Lighting = False
        btnSerahkan.LinearGradient_Background = False
        btnSerahkan.LinearGradientPen = False
        btnSerahkan.Location = New Point(135, 8)
        btnSerahkan.Margin = New Padding(0, 0, 9, 0)
        btnSerahkan.Name = "btnSerahkan"
        btnSerahkan.PenWidth = 1
        btnSerahkan.Rounding = True
        btnSerahkan.RoundingInt = 6
        btnSerahkan.Size = New Size(251, 48)
        btnSerahkan.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        btnSerahkan.TabIndex = 1
        btnSerahkan.Tag = "Cyber"
        btnSerahkan.TextButton = "PROSES / SERAHKAN PERMINTAAN"
        btnSerahkan.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        btnSerahkan.Timer_Effect_1 = 5
        btnSerahkan.Timer_RGB = 300
        ' 
        ' tabStok
        ' 
        tabStok.BackColor = Color.FromArgb(CByte(15), CByte(20), CByte(26))
        tabStok.Controls.Add(pnlStok)
        tabStok.Location = New Point(4, 36)
        tabStok.Margin = New Padding(3, 4, 3, 4)
        tabStok.Name = "tabStok"
        tabStok.Size = New Size(1341, 701)
        tabStok.TabIndex = 1
        tabStok.Text = "Stok Alat & Perlengkapan"
        ' 
        ' pnlStok
        ' 
        pnlStok.Controls.Add(gStok)
        pnlStok.Controls.Add(pnlBarStok)
        pnlStok.Dock = DockStyle.Fill
        pnlStok.Location = New Point(0, 0)
        pnlStok.Margin = New Padding(3, 4, 3, 4)
        pnlStok.Name = "pnlStok"
        pnlStok.Padding = New Padding(11, 13, 11, 13)
        pnlStok.Size = New Size(1341, 701)
        pnlStok.TabIndex = 0
        ' 
        ' gStok
        ' 
        gStok.AllowUserToAddRows = False
        gStok.AllowUserToDeleteRows = False
        gStok.BackgroundColor = Color.FromArgb(CByte(24), CByte(32), CByte(42))
        gStok.BorderStyle = BorderStyle.None
        gStok.ColumnHeadersHeight = 29
        gStok.Dock = DockStyle.Fill
        gStok.EnableHeadersVisualStyles = False
        gStok.Location = New Point(11, 77)
        gStok.Margin = New Padding(3, 4, 3, 4)
        gStok.MultiSelect = False
        gStok.Name = "gStok"
        gStok.ReadOnly = True
        gStok.RowHeadersVisible = False
        gStok.RowHeadersWidth = 51
        gStok.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gStok.Size = New Size(1319, 611)
        gStok.TabIndex = 0
        ' 
        ' pnlBarStok
        ' 
        pnlBarStok.AutoSize = True
        pnlBarStok.Controls.Add(btnStokMasuk)
        pnlBarStok.Controls.Add(btnKoreksi)
        pnlBarStok.Controls.Add(lblInfo)
        pnlBarStok.Dock = DockStyle.Top
        pnlBarStok.Location = New Point(11, 13)
        pnlBarStok.Margin = New Padding(3, 4, 3, 4)
        pnlBarStok.Name = "pnlBarStok"
        pnlBarStok.Padding = New Padding(0, 8, 0, 8)
        pnlBarStok.Size = New Size(1319, 64)
        pnlBarStok.TabIndex = 1
        ' 
        ' btnStokMasuk
        ' 
        btnStokMasuk.Alpha = 255
        btnStokMasuk.BackColor = Color.Transparent
        btnStokMasuk.Background = True
        btnStokMasuk.Background_WidthPen = 1F
        btnStokMasuk.BackgroundPen = False
        btnStokMasuk.ColorBackground = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        btnStokMasuk.ColorBackground_1 = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        btnStokMasuk.ColorBackground_2 = Color.FromArgb(CByte(13), CByte(148), CByte(136))
        btnStokMasuk.ColorBackground_Pen = Color.FromArgb(CByte(48), CByte(63), CByte(80))
        btnStokMasuk.ColorLighting = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        btnStokMasuk.ColorPen_1 = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        btnStokMasuk.ColorPen_2 = Color.FromArgb(CByte(13), CByte(148), CByte(136))
        btnStokMasuk.Cursor = Cursors.Hand
        btnStokMasuk.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom
        btnStokMasuk.Effect_1 = False
        btnStokMasuk.Effect_1_ColorBackground = Color.FromArgb(CByte(29), CByte(200), CByte(238))
        btnStokMasuk.Effect_1_Transparency = 25
        btnStokMasuk.Effect_2 = False
        btnStokMasuk.Effect_2_ColorBackground = Color.White
        btnStokMasuk.Effect_2_Transparency = 20
        btnStokMasuk.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnStokMasuk.ForeColor = Color.FromArgb(CByte(15), CByte(20), CByte(26))
        btnStokMasuk.Lighting = False
        btnStokMasuk.LinearGradient_Background = False
        btnStokMasuk.LinearGradientPen = False
        btnStokMasuk.Location = New Point(0, 8)
        btnStokMasuk.Margin = New Padding(0, 0, 9, 0)
        btnStokMasuk.Name = "btnStokMasuk"
        btnStokMasuk.PenWidth = 1
        btnStokMasuk.Rounding = True
        btnStokMasuk.RoundingInt = 6
        btnStokMasuk.Size = New Size(137, 48)
        btnStokMasuk.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        btnStokMasuk.TabIndex = 0
        btnStokMasuk.Tag = "Cyber"
        btnStokMasuk.TextButton = "STOK MASUK"
        btnStokMasuk.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        btnStokMasuk.Timer_Effect_1 = 5
        btnStokMasuk.Timer_RGB = 300
        ' 
        ' btnKoreksi
        ' 
        btnKoreksi.Alpha = 255
        btnKoreksi.BackColor = Color.Transparent
        btnKoreksi.Background = True
        btnKoreksi.Background_WidthPen = 1F
        btnKoreksi.BackgroundPen = True
        btnKoreksi.ColorBackground = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        btnKoreksi.ColorBackground_1 = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        btnKoreksi.ColorBackground_2 = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        btnKoreksi.ColorBackground_Pen = Color.FromArgb(CByte(48), CByte(63), CByte(80))
        btnKoreksi.ColorLighting = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        btnKoreksi.ColorPen_1 = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        btnKoreksi.ColorPen_2 = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        btnKoreksi.Cursor = Cursors.Hand
        btnKoreksi.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom
        btnKoreksi.Effect_1 = False
        btnKoreksi.Effect_1_ColorBackground = Color.FromArgb(CByte(29), CByte(200), CByte(238))
        btnKoreksi.Effect_1_Transparency = 25
        btnKoreksi.Effect_2 = False
        btnKoreksi.Effect_2_ColorBackground = Color.White
        btnKoreksi.Effect_2_Transparency = 20
        btnKoreksi.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnKoreksi.ForeColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        btnKoreksi.Lighting = False
        btnKoreksi.LinearGradient_Background = False
        btnKoreksi.LinearGradientPen = False
        btnKoreksi.Location = New Point(146, 8)
        btnKoreksi.Margin = New Padding(0, 0, 18, 0)
        btnKoreksi.Name = "btnKoreksi"
        btnKoreksi.PenWidth = 1
        btnKoreksi.Rounding = True
        btnKoreksi.RoundingInt = 6
        btnKoreksi.Size = New Size(137, 48)
        btnKoreksi.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        btnKoreksi.TabIndex = 1
        btnKoreksi.Tag = "Cyber"
        btnKoreksi.TextButton = "KOREKSI STOK"
        btnKoreksi.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        btnKoreksi.Timer_Effect_1 = 5
        btnKoreksi.Timer_RGB = 300
        ' 
        ' lblInfo
        ' 
        lblInfo.AutoSize = True
        lblInfo.Font = New Font("Segoe UI", 9F)
        lblInfo.ForeColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        lblInfo.Location = New Point(306, 21)
        lblInfo.Margin = New Padding(5, 13, 0, 0)
        lblInfo.Name = "lblInfo"
        lblInfo.Size = New Size(0, 20)
        lblInfo.TabIndex = 2
        ' 
        ' tabMutasi
        ' 
        tabMutasi.BackColor = Color.FromArgb(CByte(15), CByte(20), CByte(26))
        tabMutasi.Controls.Add(pnlMutasi)
        tabMutasi.Location = New Point(4, 36)
        tabMutasi.Margin = New Padding(3, 4, 3, 4)
        tabMutasi.Name = "tabMutasi"
        tabMutasi.Size = New Size(1341, 701)
        tabMutasi.TabIndex = 2
        tabMutasi.Text = "Riwayat Mutasi"
        ' 
        ' pnlMutasi
        ' 
        pnlMutasi.Controls.Add(gMut)
        pnlMutasi.Controls.Add(pnlBarMut)
        pnlMutasi.Dock = DockStyle.Fill
        pnlMutasi.Location = New Point(0, 0)
        pnlMutasi.Margin = New Padding(3, 4, 3, 4)
        pnlMutasi.Name = "pnlMutasi"
        pnlMutasi.Padding = New Padding(11, 13, 11, 13)
        pnlMutasi.Size = New Size(1341, 701)
        pnlMutasi.TabIndex = 0
        ' 
        ' gMut
        ' 
        gMut.AllowUserToAddRows = False
        gMut.AllowUserToDeleteRows = False
        gMut.BackgroundColor = Color.FromArgb(CByte(24), CByte(32), CByte(42))
        gMut.BorderStyle = BorderStyle.None
        gMut.ColumnHeadersHeight = 29
        gMut.Dock = DockStyle.Fill
        gMut.EnableHeadersVisualStyles = False
        gMut.Location = New Point(11, 85)
        gMut.Margin = New Padding(3, 4, 3, 4)
        gMut.MultiSelect = False
        gMut.Name = "gMut"
        gMut.ReadOnly = True
        gMut.RowHeadersVisible = False
        gMut.RowHeadersWidth = 51
        gMut.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gMut.Size = New Size(1319, 603)
        gMut.TabIndex = 0
        ' 
        ' pnlBarMut
        ' 
        pnlBarMut.AutoSize = True
        pnlBarMut.Controls.Add(btnEkspor)
        pnlBarMut.Dock = DockStyle.Top
        pnlBarMut.Location = New Point(11, 13)
        pnlBarMut.Margin = New Padding(3, 4, 3, 4)
        pnlBarMut.Name = "pnlBarMut"
        pnlBarMut.Padding = New Padding(0, 8, 0, 8)
        pnlBarMut.Size = New Size(1319, 72)
        pnlBarMut.TabIndex = 1
        ' 
        ' btnEkspor
        ' 
        btnEkspor.Alpha = 255
        btnEkspor.BackColor = Color.Transparent
        btnEkspor.Background = True
        btnEkspor.Background_WidthPen = 1F
        btnEkspor.BackgroundPen = True
        btnEkspor.ColorBackground = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        btnEkspor.ColorBackground_1 = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        btnEkspor.ColorBackground_2 = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        btnEkspor.ColorBackground_Pen = Color.FromArgb(CByte(48), CByte(63), CByte(80))
        btnEkspor.ColorLighting = Color.FromArgb(CByte(48), CByte(63), CByte(80))
        btnEkspor.ColorPen_1 = Color.FromArgb(CByte(48), CByte(63), CByte(80))
        btnEkspor.ColorPen_2 = Color.FromArgb(CByte(48), CByte(63), CByte(80))
        btnEkspor.Cursor = Cursors.Hand
        btnEkspor.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom
        btnEkspor.Effect_1 = False
        btnEkspor.Effect_1_ColorBackground = Color.FromArgb(CByte(29), CByte(200), CByte(238))
        btnEkspor.Effect_1_Transparency = 25
        btnEkspor.Effect_2 = False
        btnEkspor.Effect_2_ColorBackground = Color.White
        btnEkspor.Effect_2_Transparency = 20
        btnEkspor.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnEkspor.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        btnEkspor.Lighting = False
        btnEkspor.LinearGradient_Background = False
        btnEkspor.LinearGradientPen = False
        btnEkspor.Location = New Point(3, 12)
        btnEkspor.Margin = New Padding(3, 4, 3, 4)
        btnEkspor.Name = "btnEkspor"
        btnEkspor.PenWidth = 1
        btnEkspor.Rounding = True
        btnEkspor.RoundingInt = 6
        btnEkspor.Size = New Size(160, 48)
        btnEkspor.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        btnEkspor.TabIndex = 0
        btnEkspor.Tag = "Cyber"
        btnEkspor.TextButton = "EKSPOR CSV"
        btnEkspor.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        btnEkspor.Timer_Effect_1 = 5
        btnEkspor.Timer_RGB = 300
        ' 
        ' LogistikPanel
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(15), CByte(20), CByte(26))
        Controls.Add(tabMain)
        Controls.Add(pnlTop)
        Margin = New Padding(3, 4, 3, 4)
        Name = "LogistikPanel"
        Size = New Size(1289, 417)
        pnlTop.ResumeLayout(False)
        pnlTop.PerformLayout()
        tabMain.ResumeLayout(False)
        tabPermintaan.ResumeLayout(False)
        pnlPermintaan.ResumeLayout(False)
        pnlPermintaan.PerformLayout()
        CType(gReq, ComponentModel.ISupportInitialize).EndInit()
        pnlBarReq.ResumeLayout(False)
        tabStok.ResumeLayout(False)
        pnlStok.ResumeLayout(False)
        pnlStok.PerformLayout()
        CType(gStok, ComponentModel.ISupportInitialize).EndInit()
        pnlBarStok.ResumeLayout(False)
        pnlBarStok.PerformLayout()
        tabMutasi.ResumeLayout(False)
        pnlMutasi.ResumeLayout(False)
        pnlMutasi.PerformLayout()
        CType(gMut, ComponentModel.ISupportInitialize).EndInit()
        pnlBarMut.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents pnlTopAccent As System.Windows.Forms.Panel
    Friend WithEvents lblPanelTitle As System.Windows.Forms.Label
    Friend WithEvents tabMain As System.Windows.Forms.TabControl
    Friend WithEvents tabPermintaan As System.Windows.Forms.TabPage
    Friend WithEvents pnlPermintaan As System.Windows.Forms.Panel
    Friend WithEvents gReq As System.Windows.Forms.DataGridView
    Friend WithEvents pnlBarReq As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnRefresh As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnSerahkan As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents tabStok As System.Windows.Forms.TabPage
    Friend WithEvents pnlStok As System.Windows.Forms.Panel
    Friend WithEvents gStok As System.Windows.Forms.DataGridView
    Friend WithEvents pnlBarStok As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnStokMasuk As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnKoreksi As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents tabMutasi As System.Windows.Forms.TabPage
    Friend WithEvents pnlMutasi As System.Windows.Forms.Panel
    Friend WithEvents gMut As System.Windows.Forms.DataGridView
    Friend WithEvents pnlBarMut As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnEkspor As ReaLTaiizor.Controls.CyberButton
End Class
