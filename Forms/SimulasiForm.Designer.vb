<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SimulasiForm
    Inherits MaterialSkin.Controls.MaterialForm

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
        hudTop = New BIKA.GamePanel()
        lblJudul = New System.Windows.Forms.Label()
        tblInfo = New System.Windows.Forms.TableLayoutPanel()
        pnlEntitasInfo = New BIKA.GamePanel()
        lblEntitasJudul = New System.Windows.Forms.Label()
        lblEntitasPersen = New System.Windows.Forms.Label()
        pnlSegelInfo = New BIKA.GamePanel()
        lblSegelJudul = New System.Windows.Forms.Label()
        lblSegelPersen = New System.Windows.Forms.Label()
        stage = New System.Windows.Forms.Panel()
        picEntitas = New System.Windows.Forms.PictureBox()
        lblStatus = New System.Windows.Forms.Label()
        pnlAksi = New BIKA.GamePanel()
        flAksi = New System.Windows.Forms.FlowLayoutPanel()
        pnlTombolTengah = New System.Windows.Forms.Panel()
        btnMulai = New MaterialSkin.Controls.MaterialButton()
        btnFinal = New MaterialSkin.Controls.MaterialButton()
        tm = New System.Windows.Forms.Timer(components)
        shakeTm = New System.Windows.Forms.Timer(components)
        hudTop.SuspendLayout()
        tblInfo.SuspendLayout()
        pnlEntitasInfo.SuspendLayout()
        pnlSegelInfo.SuspendLayout()
        stage.SuspendLayout()
        CType(picEntitas, System.ComponentModel.ISupportInitialize).BeginInit()
        pnlAksi.SuspendLayout()
        pnlTombolTengah.SuspendLayout()
        SuspendLayout()
        '
        'hudTop
        '
        hudTop.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        hudTop.Controls.Add(lblJudul)
        hudTop.Dock = System.Windows.Forms.DockStyle.Top
        hudTop.Location = New System.Drawing.Point(3, 64)
        hudTop.Name = "hudTop"
        hudTop.Radius = 0
        hudTop.Size = New System.Drawing.Size(1274, 48)
        hudTop.TabIndex = 0
        hudTop.TebalBorder = 1.0F
        hudTop.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'lblJudul
        '
        lblJudul.AutoSize = True
        lblJudul.BackColor = System.Drawing.Color.Transparent
        lblJudul.Font = New System.Drawing.Font("Segoe UI", 13.0F, System.Drawing.FontStyle.Bold)
        lblJudul.ForeColor = System.Drawing.Color.FromArgb(255, 193, 7)
        lblJudul.Location = New System.Drawing.Point(16, 11)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New System.Drawing.Size(210, 25)
        lblJudul.TabIndex = 0
        lblJudul.Text = "⚔  SIMULASI MISI BIKA"
        '
        'tblInfo
        '
        tblInfo.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        tblInfo.ColumnCount = 2
        tblInfo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0F))
        tblInfo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0F))
        tblInfo.Controls.Add(pnlEntitasInfo, 0, 0)
        tblInfo.Controls.Add(pnlSegelInfo, 1, 0)
        tblInfo.Dock = System.Windows.Forms.DockStyle.Top
        tblInfo.Location = New System.Drawing.Point(3, 112)
        tblInfo.Name = "tblInfo"
        tblInfo.Padding = New System.Windows.Forms.Padding(16, 8, 16, 8)
        tblInfo.RowCount = 1
        tblInfo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0F))
        tblInfo.Size = New System.Drawing.Size(1274, 112)
        tblInfo.TabIndex = 1
        '
        'pnlEntitasInfo
        '
        pnlEntitasInfo.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        pnlEntitasInfo.Controls.Add(lblEntitasPersen)
        pnlEntitasInfo.Controls.Add(lblEntitasJudul)
        pnlEntitasInfo.Dock = System.Windows.Forms.DockStyle.Fill
        pnlEntitasInfo.Location = New System.Drawing.Point(22, 12)
        pnlEntitasInfo.Margin = New System.Windows.Forms.Padding(6, 4, 10, 4)
        pnlEntitasInfo.Name = "pnlEntitasInfo"
        pnlEntitasInfo.Padding = New System.Windows.Forms.Padding(12, 8, 12, 8)
        pnlEntitasInfo.Radius = 12
        pnlEntitasInfo.Size = New System.Drawing.Size(605, 88)
        pnlEntitasInfo.TabIndex = 0
        pnlEntitasInfo.TebalBorder = 2.0F
        pnlEntitasInfo.WarnaBorder = System.Drawing.Color.FromArgb(239, 83, 80)
        '
        'lblEntitasJudul
        '
        lblEntitasJudul.BackColor = System.Drawing.Color.Transparent
        lblEntitasJudul.Dock = System.Windows.Forms.DockStyle.Top
        lblEntitasJudul.Font = New System.Drawing.Font("Segoe UI", 11.0F, System.Drawing.FontStyle.Bold)
        lblEntitasJudul.ForeColor = System.Drawing.Color.FromArgb(239, 83, 80)
        lblEntitasJudul.Location = New System.Drawing.Point(12, 8)
        lblEntitasJudul.Name = "lblEntitasJudul"
        lblEntitasJudul.Size = New System.Drawing.Size(581, 24)
        lblEntitasJudul.TabIndex = 0
        lblEntitasJudul.Text = "ENTITAS"
        lblEntitasJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblEntitasPersen
        '
        lblEntitasPersen.BackColor = System.Drawing.Color.Transparent
        lblEntitasPersen.Dock = System.Windows.Forms.DockStyle.Fill
        lblEntitasPersen.Font = New System.Drawing.Font("Segoe UI", 28.0F, System.Drawing.FontStyle.Bold)
        lblEntitasPersen.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        lblEntitasPersen.Location = New System.Drawing.Point(12, 32)
        lblEntitasPersen.Name = "lblEntitasPersen"
        lblEntitasPersen.Size = New System.Drawing.Size(581, 48)
        lblEntitasPersen.TabIndex = 1
        lblEntitasPersen.Text = "50%"
        lblEntitasPersen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlSegelInfo
        '
        pnlSegelInfo.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        pnlSegelInfo.Controls.Add(lblSegelPersen)
        pnlSegelInfo.Controls.Add(lblSegelJudul)
        pnlSegelInfo.Dock = System.Windows.Forms.DockStyle.Fill
        pnlSegelInfo.Location = New System.Drawing.Point(647, 12)
        pnlSegelInfo.Margin = New System.Windows.Forms.Padding(10, 4, 6, 4)
        pnlSegelInfo.Name = "pnlSegelInfo"
        pnlSegelInfo.Padding = New System.Windows.Forms.Padding(12, 8, 12, 8)
        pnlSegelInfo.Radius = 12
        pnlSegelInfo.Size = New System.Drawing.Size(605, 88)
        pnlSegelInfo.TabIndex = 1
        pnlSegelInfo.TebalBorder = 2.0F
        pnlSegelInfo.WarnaBorder = System.Drawing.Color.FromArgb(0, 229, 197)
        '
        'lblSegelJudul
        '
        lblSegelJudul.BackColor = System.Drawing.Color.Transparent
        lblSegelJudul.Dock = System.Windows.Forms.DockStyle.Top
        lblSegelJudul.Font = New System.Drawing.Font("Segoe UI", 11.0F, System.Drawing.FontStyle.Bold)
        lblSegelJudul.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        lblSegelJudul.Location = New System.Drawing.Point(12, 8)
        lblSegelJudul.Name = "lblSegelJudul"
        lblSegelJudul.Size = New System.Drawing.Size(581, 24)
        lblSegelJudul.TabIndex = 0
        lblSegelJudul.Text = "SEGEL"
        lblSegelJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblSegelPersen
        '
        lblSegelPersen.BackColor = System.Drawing.Color.Transparent
        lblSegelPersen.Dock = System.Windows.Forms.DockStyle.Fill
        lblSegelPersen.Font = New System.Drawing.Font("Segoe UI", 28.0F, System.Drawing.FontStyle.Bold)
        lblSegelPersen.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        lblSegelPersen.Location = New System.Drawing.Point(12, 32)
        lblSegelPersen.Name = "lblSegelPersen"
        lblSegelPersen.Size = New System.Drawing.Size(581, 48)
        lblSegelPersen.TabIndex = 1
        lblSegelPersen.Text = "50%"
        lblSegelPersen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'stage
        '
        stage.BackColor = System.Drawing.Color.Black
        stage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        stage.Controls.Add(picEntitas)
        stage.Controls.Add(lblStatus)
        stage.Dock = System.Windows.Forms.DockStyle.Fill
        stage.Location = New System.Drawing.Point(3, 224)
        stage.Name = "stage"
        stage.Size = New System.Drawing.Size(1274, 349)
        stage.TabIndex = 2
        '
        'picEntitas
        '
        picEntitas.BackColor = System.Drawing.Color.Transparent
        picEntitas.Location = New System.Drawing.Point(540, 12)
        picEntitas.Name = "picEntitas"
        picEntitas.Size = New System.Drawing.Size(150, 300)
        picEntitas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        picEntitas.TabIndex = 0
        picEntitas.TabStop = False
        '
        'lblStatus
        '
        lblStatus.BackColor = System.Drawing.Color.FromArgb(200, 13, 18, 22)
        lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom
        lblStatus.Font = New System.Drawing.Font("Segoe UI", 10.0F)
        lblStatus.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        lblStatus.Location = New System.Drawing.Point(0, 319)
        lblStatus.Name = "lblStatus"
        lblStatus.Padding = New System.Windows.Forms.Padding(12, 6, 0, 0)
        lblStatus.Size = New System.Drawing.Size(1274, 30)
        lblStatus.TabIndex = 1
        lblStatus.Text = "Tekan MULAI untuk memulai pertarungan."
        lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlAksi
        '
        pnlAksi.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        pnlAksi.Controls.Add(flAksi)
        pnlAksi.Controls.Add(pnlTombolTengah)
        pnlAksi.Dock = System.Windows.Forms.DockStyle.Bottom
        pnlAksi.Location = New System.Drawing.Point(3, 573)
        pnlAksi.Name = "pnlAksi"
        pnlAksi.Padding = New System.Windows.Forms.Padding(12, 8, 12, 8)
        pnlAksi.Radius = 0
        pnlAksi.Size = New System.Drawing.Size(1274, 224)
        pnlAksi.TabIndex = 3
        pnlAksi.TebalBorder = 1.0F
        pnlAksi.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'flAksi
        '
        flAksi.AutoScroll = True
        flAksi.BackColor = System.Drawing.Color.Transparent
        flAksi.Dock = System.Windows.Forms.DockStyle.Fill
        flAksi.Location = New System.Drawing.Point(12, 8)
        flAksi.Name = "flAksi"
        flAksi.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        flAksi.Size = New System.Drawing.Size(1250, 140)
        flAksi.TabIndex = 0
        flAksi.Visible = False
        '
        'pnlTombolTengah
        '
        pnlTombolTengah.BackColor = System.Drawing.Color.Transparent
        pnlTombolTengah.Controls.Add(btnMulai)
        pnlTombolTengah.Controls.Add(btnFinal)
        pnlTombolTengah.Dock = System.Windows.Forms.DockStyle.Bottom
        pnlTombolTengah.Location = New System.Drawing.Point(12, 148)
        pnlTombolTengah.Name = "pnlTombolTengah"
        pnlTombolTengah.Size = New System.Drawing.Size(1250, 68)
        pnlTombolTengah.TabIndex = 1
        '
        'btnMulai
        '
        btnMulai.AutoSize = False
        btnMulai.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        btnMulai.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default
        btnMulai.Depth = 0
        btnMulai.HighEmphasis = True
        btnMulai.Icon = Nothing
        btnMulai.Location = New System.Drawing.Point(510, 10)
        btnMulai.Margin = New System.Windows.Forms.Padding(4)
        btnMulai.MouseState = MaterialSkin.MouseState.HOVER
        btnMulai.Name = "btnMulai"
        btnMulai.NoAccentTextColor = System.Drawing.Color.Empty
        btnMulai.Size = New System.Drawing.Size(230, 48)
        btnMulai.TabIndex = 0
        btnMulai.Text = "MULAI"
        btnMulai.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        btnMulai.UseAccentColor = True
        btnMulai.UseVisualStyleBackColor = True
        '
        'btnFinal
        '
        btnFinal.AutoSize = False
        btnFinal.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        btnFinal.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default
        btnFinal.Depth = 0
        btnFinal.Enabled = False
        btnFinal.HighEmphasis = True
        btnFinal.Icon = Nothing
        btnFinal.Location = New System.Drawing.Point(495, 10)
        btnFinal.Margin = New System.Windows.Forms.Padding(4)
        btnFinal.MouseState = MaterialSkin.MouseState.HOVER
        btnFinal.Name = "btnFinal"
        btnFinal.NoAccentTextColor = System.Drawing.Color.Empty
        btnFinal.Size = New System.Drawing.Size(260, 48)
        btnFinal.TabIndex = 1
        btnFinal.Text = "LAPORKAN HASIL"
        btnFinal.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        btnFinal.UseAccentColor = False
        btnFinal.UseVisualStyleBackColor = True
        btnFinal.Visible = False
        '
        'tm
        '
        tm.Interval = 1000
        '
        'shakeTm
        '
        shakeTm.Interval = 40
        '
        'SimulasiForm
        '
        AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        ClientSize = New System.Drawing.Size(1280, 800)
        Controls.Add(stage)
        Controls.Add(pnlAksi)
        Controls.Add(tblInfo)
        Controls.Add(hudTop)
        Name = "SimulasiForm"
        Padding = New System.Windows.Forms.Padding(3, 64, 3, 3)
        Sizable = True
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Text = "Simulasi Misi BIKA"
        WindowState = System.Windows.Forms.FormWindowState.Maximized
        hudTop.ResumeLayout(False)
        hudTop.PerformLayout()
        tblInfo.ResumeLayout(False)
        pnlEntitasInfo.ResumeLayout(False)
        pnlSegelInfo.ResumeLayout(False)
        stage.ResumeLayout(False)
        CType(picEntitas, System.ComponentModel.ISupportInitialize).EndInit()
        pnlAksi.ResumeLayout(False)
        pnlTombolTengah.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents hudTop As BIKA.GamePanel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents tblInfo As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlEntitasInfo As BIKA.GamePanel
    Friend WithEvents lblEntitasJudul As System.Windows.Forms.Label
    Friend WithEvents lblEntitasPersen As System.Windows.Forms.Label
    Friend WithEvents pnlSegelInfo As BIKA.GamePanel
    Friend WithEvents lblSegelJudul As System.Windows.Forms.Label
    Friend WithEvents lblSegelPersen As System.Windows.Forms.Label
    Friend WithEvents stage As System.Windows.Forms.Panel
    Friend WithEvents picEntitas As System.Windows.Forms.PictureBox
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents pnlAksi As BIKA.GamePanel
    Friend WithEvents flAksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents pnlTombolTengah As System.Windows.Forms.Panel
    Friend WithEvents btnMulai As MaterialSkin.Controls.MaterialButton
    Friend WithEvents btnFinal As MaterialSkin.Controls.MaterialButton
    Friend WithEvents tm As System.Windows.Forms.Timer
    Friend WithEvents shakeTm As System.Windows.Forms.Timer
End Class
