<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AgenPanel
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
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.pnlTopAccent = New System.Windows.Forms.Panel()
        Me.lblPanelTitle = New System.Windows.Forms.Label()
        Me.pnlToolbar = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnRefresh = New ReaLTaiizor.Controls.CyberButton()
        Me.btnTerima = New ReaLTaiizor.Controls.CyberButton()
        Me.btnTolak = New ReaLTaiizor.Controls.CyberButton()
        Me.btnMinta = New ReaLTaiizor.Controls.CyberButton()
        Me.btnSimulasi = New ReaLTaiizor.Controls.CyberButton()
        Me.pnlGrid = New System.Windows.Forms.Panel()
        Me.g = New System.Windows.Forms.DataGridView()
        Me.pnlTop.SuspendLayout()
        Me.pnlToolbar.SuspendLayout()
        Me.pnlGrid.SuspendLayout()
        CType(Me.g, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlTop.Controls.Add(Me.pnlToolbar)
        Me.pnlTop.Controls.Add(Me.lblPanelTitle)
        Me.pnlTop.Controls.Add(Me.pnlTopAccent)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(1180, 100)
        Me.pnlTop.TabIndex = 0
        '
        'pnlTopAccent
        '
        Me.pnlTopAccent.BackColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pnlTopAccent.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlTopAccent.Location = New System.Drawing.Point(0, 98)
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
        Me.lblPanelTitle.TabIndex = 1
        Me.lblPanelTitle.Text = "PANEL AGEN"
        '
        'pnlToolbar
        '
        Me.pnlToolbar.AutoSize = True
        Me.pnlToolbar.Controls.Add(Me.btnRefresh)
        Me.pnlToolbar.Controls.Add(Me.btnTerima)
        Me.pnlToolbar.Controls.Add(Me.btnTolak)
        Me.pnlToolbar.Controls.Add(Me.btnMinta)
        Me.pnlToolbar.Controls.Add(Me.btnSimulasi)
        Me.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlToolbar.Location = New System.Drawing.Point(0, 46)
        Me.pnlToolbar.Name = "pnlToolbar"
        Me.pnlToolbar.Padding = New System.Windows.Forms.Padding(10, 6, 10, 6)
        Me.pnlToolbar.Size = New System.Drawing.Size(1180, 52)
        Me.pnlToolbar.TabIndex = 2
        Me.pnlToolbar.WrapContents = False
        '
        'btnRefresh
        '
        Me.btnRefresh.Alpha = 255
        Me.btnRefresh.Background = True
        Me.btnRefresh.Background_WidthPen = 1.0!
        Me.btnRefresh.BackgroundPen = True
        Me.btnRefresh.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnRefresh.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnRefresh.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnRefresh.ColorBackground_Pen = System.Drawing.Color.FromArgb(48, 63, 80)
        Me.btnRefresh.ColorLighting = System.Drawing.Color.FromArgb(48, 63, 80)
        Me.btnRefresh.ColorPen_1 = System.Drawing.Color.FromArgb(48, 63, 80)
        Me.btnRefresh.ColorPen_2 = System.Drawing.Color.FromArgb(48, 63, 80)
        Me.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefresh.Effect_1 = False
        Me.btnRefresh.Effect_2 = False
        Me.btnRefresh.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.btnRefresh.Lighting = False
        Me.btnRefresh.LinearGradient_Background = False
        Me.btnRefresh.LinearGradientPen = False
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.PenWidth = 1
        Me.btnRefresh.RGB = False
        Me.btnRefresh.Rounding = True
        Me.btnRefresh.RoundingInt = 6
        Me.btnRefresh.Size = New System.Drawing.Size(110, 36)
        Me.btnRefresh.TabIndex = 0
        Me.btnRefresh.TextButton = "SEGARKAN"
        '
        'btnTerima
        '
        Me.btnTerima.Alpha = 255
        Me.btnTerima.Background = True
        Me.btnTerima.Background_WidthPen = 1.0!
        Me.btnTerima.BackgroundPen = False
        Me.btnTerima.ColorBackground = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnTerima.ColorBackground_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnTerima.ColorBackground_2 = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.btnTerima.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnTerima.ColorLighting = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnTerima.ColorPen_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnTerima.ColorPen_2 = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.btnTerima.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTerima.Effect_1 = False
        Me.btnTerima.Effect_2 = False
        Me.btnTerima.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTerima.ForeColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.btnTerima.Lighting = False
        Me.btnTerima.LinearGradient_Background = False
        Me.btnTerima.LinearGradientPen = False
        Me.btnTerima.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
        Me.btnTerima.Name = "btnTerima"
        Me.btnTerima.PenWidth = 1
        Me.btnTerima.RGB = False
        Me.btnTerima.Rounding = True
        Me.btnTerima.RoundingInt = 6
        Me.btnTerima.Size = New System.Drawing.Size(120, 36)
        Me.btnTerima.TabIndex = 1
        Me.btnTerima.TextButton = "TERIMA MISI"
        '
        'btnTolak
        '
        Me.btnTolak.Alpha = 255
        Me.btnTolak.Background = True
        Me.btnTolak.Background_WidthPen = 1.0!
        Me.btnTolak.BackgroundPen = True
        Me.btnTolak.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnTolak.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnTolak.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnTolak.ColorBackground_Pen = System.Drawing.Color.FromArgb(185, 28, 28)
        Me.btnTolak.ColorLighting = System.Drawing.Color.FromArgb(185, 28, 28)
        Me.btnTolak.ColorPen_1 = System.Drawing.Color.FromArgb(185, 28, 28)
        Me.btnTolak.ColorPen_2 = System.Drawing.Color.FromArgb(185, 28, 28)
        Me.btnTolak.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTolak.Effect_1 = False
        Me.btnTolak.Effect_2 = False
        Me.btnTolak.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTolak.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnTolak.Lighting = False
        Me.btnTolak.LinearGradient_Background = False
        Me.btnTolak.LinearGradientPen = False
        Me.btnTolak.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
        Me.btnTolak.Name = "btnTolak"
        Me.btnTolak.PenWidth = 1
        Me.btnTolak.RGB = False
        Me.btnTolak.Rounding = True
        Me.btnTolak.RoundingInt = 6
        Me.btnTolak.Size = New System.Drawing.Size(110, 36)
        Me.btnTolak.TabIndex = 2
        Me.btnTolak.TextButton = "TOLAK MISI"
        '
        'btnMinta
        '
        Me.btnMinta.Alpha = 255
        Me.btnMinta.Background = True
        Me.btnMinta.Background_WidthPen = 1.0!
        Me.btnMinta.BackgroundPen = False
        Me.btnMinta.ColorBackground = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnMinta.ColorBackground_1 = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnMinta.ColorBackground_2 = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.btnMinta.ColorBackground_Pen = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnMinta.ColorLighting = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnMinta.ColorPen_1 = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.btnMinta.ColorPen_2 = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.btnMinta.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMinta.Effect_1 = False
        Me.btnMinta.Effect_2 = False
        Me.btnMinta.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnMinta.ForeColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.btnMinta.Lighting = False
        Me.btnMinta.LinearGradient_Background = False
        Me.btnMinta.LinearGradientPen = False
        Me.btnMinta.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
        Me.btnMinta.Name = "btnMinta"
        Me.btnMinta.PenWidth = 1
        Me.btnMinta.RGB = False
        Me.btnMinta.Rounding = True
        Me.btnMinta.RoundingInt = 6
        Me.btnMinta.Size = New System.Drawing.Size(190, 36)
        Me.btnMinta.TabIndex = 3
        Me.btnMinta.TextButton = "MINTA ALAT & PERLENGKAPAN"
        '
        'btnSimulasi
        '
        Me.btnSimulasi.Alpha = 255
        Me.btnSimulasi.Background = True
        Me.btnSimulasi.Background_WidthPen = 1.0!
        Me.btnSimulasi.BackgroundPen = False
        Me.btnSimulasi.ColorBackground = System.Drawing.Color.FromArgb(126, 34, 206)
        Me.btnSimulasi.ColorBackground_1 = System.Drawing.Color.FromArgb(126, 34, 206)
        Me.btnSimulasi.ColorBackground_2 = System.Drawing.Color.FromArgb(109, 40, 217)
        Me.btnSimulasi.ColorBackground_Pen = System.Drawing.Color.FromArgb(126, 34, 206)
        Me.btnSimulasi.ColorLighting = System.Drawing.Color.FromArgb(167, 139, 250)
        Me.btnSimulasi.ColorPen_1 = System.Drawing.Color.FromArgb(126, 34, 206)
        Me.btnSimulasi.ColorPen_2 = System.Drawing.Color.FromArgb(109, 40, 217)
        Me.btnSimulasi.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimulasi.Effect_1 = False
        Me.btnSimulasi.Effect_2 = False
        Me.btnSimulasi.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimulasi.ForeColor = System.Drawing.Color.White
        Me.btnSimulasi.Lighting = False
        Me.btnSimulasi.LinearGradient_Background = False
        Me.btnSimulasi.LinearGradientPen = False
        Me.btnSimulasi.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
        Me.btnSimulasi.Name = "btnSimulasi"
        Me.btnSimulasi.PenWidth = 1
        Me.btnSimulasi.RGB = False
        Me.btnSimulasi.Rounding = True
        Me.btnSimulasi.RoundingInt = 6
        Me.btnSimulasi.Size = New System.Drawing.Size(220, 36)
        Me.btnSimulasi.TabIndex = 4
        Me.btnSimulasi.TextButton = "SIMULASI & LAPOR HASIL"
        '
        'pnlGrid
        '
        Me.pnlGrid.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.pnlGrid.Controls.Add(Me.g)
        Me.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGrid.Location = New System.Drawing.Point(0, 100)
        Me.pnlGrid.Name = "pnlGrid"
        Me.pnlGrid.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
        Me.pnlGrid.Size = New System.Drawing.Size(1180, 500)
        Me.pnlGrid.TabIndex = 1
        '
        'g
        '
        Me.g.AllowUserToAddRows = False
        Me.g.AllowUserToDeleteRows = False
        Me.g.BackgroundColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.g.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.g.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.g.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.g.ColumnHeadersHeight = 36
        Me.g.Dock = System.Windows.Forms.DockStyle.Fill
        Me.g.EnableHeadersVisualStyles = False
        Me.g.GridColor = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.g.MultiSelect = False
        Me.g.Name = "g"
        Me.g.ReadOnly = True
        Me.g.RowHeadersVisible = False
        Me.g.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.g.TabIndex = 0
        '
        'AgenPanel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.Controls.Add(Me.pnlGrid)
        Me.Controls.Add(Me.pnlTop)
        Me.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Name = "AgenPanel"
        Me.Size = New System.Drawing.Size(900, 540)
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.pnlToolbar.ResumeLayout(False)
        Me.pnlToolbar.PerformLayout()
        Me.pnlGrid.ResumeLayout(False)
        CType(Me.g, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents pnlTopAccent As System.Windows.Forms.Panel
    Friend WithEvents lblPanelTitle As System.Windows.Forms.Label
    Friend WithEvents pnlToolbar As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnRefresh As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnTerima As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnTolak As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnMinta As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnSimulasi As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents pnlGrid As System.Windows.Forms.Panel
    Friend WithEvents g As System.Windows.Forms.DataGridView
End Class
