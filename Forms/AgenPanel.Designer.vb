<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AgenPanel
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
        header = New BIKA.GamePanel()
        picAvatar = New System.Windows.Forms.PictureBox()
        lblNama = New System.Windows.Forms.Label()
        lblPeran = New System.Windows.Forms.Label()
        barisKpi = New System.Windows.Forms.FlowLayoutPanel()
        kTotal = New BIKA.KpiCard()
        kAktif = New BIKA.KpiCard()
        kContain = New BIKA.KpiCard()
        kDeath = New BIKA.KpiCard()
        btnSegar = New System.Windows.Forms.Button()
        papan = New System.Windows.Forms.FlowLayoutPanel()
        lblKosong = New System.Windows.Forms.Label()
        header.SuspendLayout()
        CType(picAvatar, System.ComponentModel.ISupportInitialize).BeginInit()
        barisKpi.SuspendLayout()
        papan.SuspendLayout()
        SuspendLayout()
        '
        'header
        '
        header.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        header.Controls.Add(picAvatar)
        header.Controls.Add(lblNama)
        header.Controls.Add(lblPeran)
        header.Dock = System.Windows.Forms.DockStyle.Top
        header.Location = New System.Drawing.Point(0, 0)
        header.Name = "header"
        header.Radius = 0
        header.Size = New System.Drawing.Size(1100, 86)
        header.TabIndex = 0
        header.TebalBorder = 1.0F
        header.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'picAvatar
        '
        picAvatar.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        picAvatar.Location = New System.Drawing.Point(16, 11)
        picAvatar.Name = "picAvatar"
        picAvatar.Size = New System.Drawing.Size(64, 64)
        picAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        picAvatar.TabIndex = 0
        picAvatar.TabStop = False
        '
        'lblNama
        '
        lblNama.AutoSize = True
        lblNama.BackColor = System.Drawing.Color.Transparent
        lblNama.Font = New System.Drawing.Font("Segoe UI", 17.0F, System.Drawing.FontStyle.Bold)
        lblNama.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        lblNama.Location = New System.Drawing.Point(92, 14)
        lblNama.Name = "lblNama"
        lblNama.Size = New System.Drawing.Size(124, 31)
        lblNama.TabIndex = 1
        lblNama.Text = "Agen BIKA"
        '
        'lblPeran
        '
        lblPeran.AutoSize = True
        lblPeran.BackColor = System.Drawing.Color.Transparent
        lblPeran.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        lblPeran.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        lblPeran.Location = New System.Drawing.Point(94, 48)
        lblPeran.Name = "lblPeran"
        lblPeran.Size = New System.Drawing.Size(218, 17)
        lblPeran.TabIndex = 2
        lblPeran.Text = "AGEN LAPANGAN  •  Dek Misi Pribadi"
        '
        'barisKpi
        '
        barisKpi.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        barisKpi.Controls.Add(kTotal)
        barisKpi.Controls.Add(kAktif)
        barisKpi.Controls.Add(kContain)
        barisKpi.Controls.Add(kDeath)
        barisKpi.Controls.Add(btnSegar)
        barisKpi.Dock = System.Windows.Forms.DockStyle.Top
        barisKpi.Location = New System.Drawing.Point(0, 86)
        barisKpi.Name = "barisKpi"
        barisKpi.Padding = New System.Windows.Forms.Padding(10, 6, 10, 6)
        barisKpi.Size = New System.Drawing.Size(1100, 122)
        barisKpi.TabIndex = 1
        barisKpi.WrapContents = False
        '
        'kTotal
        '
        kTotal.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        kTotal.Location = New System.Drawing.Point(16, 12)
        kTotal.Margin = New System.Windows.Forms.Padding(6)
        kTotal.Name = "kTotal"
        kTotal.Radius = 12
        kTotal.Size = New System.Drawing.Size(220, 96)
        kTotal.TabIndex = 0
        kTotal.TebalBorder = 1.0F
        kTotal.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'kAktif
        '
        kAktif.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        kAktif.Location = New System.Drawing.Point(248, 12)
        kAktif.Margin = New System.Windows.Forms.Padding(6)
        kAktif.Name = "kAktif"
        kAktif.Radius = 12
        kAktif.Size = New System.Drawing.Size(220, 96)
        kAktif.TabIndex = 1
        kAktif.TebalBorder = 1.0F
        kAktif.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'kContain
        '
        kContain.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        kContain.Location = New System.Drawing.Point(480, 12)
        kContain.Margin = New System.Windows.Forms.Padding(6)
        kContain.Name = "kContain"
        kContain.Radius = 12
        kContain.Size = New System.Drawing.Size(220, 96)
        kContain.TabIndex = 2
        kContain.TebalBorder = 1.0F
        kContain.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'kDeath
        '
        kDeath.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        kDeath.Location = New System.Drawing.Point(712, 12)
        kDeath.Margin = New System.Windows.Forms.Padding(6)
        kDeath.Name = "kDeath"
        kDeath.Radius = 12
        kDeath.Size = New System.Drawing.Size(220, 96)
        kDeath.TabIndex = 3
        kDeath.TebalBorder = 1.0F
        kDeath.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'btnSegar
        '
        btnSegar.BackColor = System.Drawing.Color.FromArgb(0, 77, 64)
        btnSegar.Cursor = System.Windows.Forms.Cursors.Hand
        btnSegar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnSegar.FlatAppearance.BorderSize = 2
        btnSegar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnSegar.Font = New System.Drawing.Font("Segoe UI", 12.0F, System.Drawing.FontStyle.Bold)
        btnSegar.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnSegar.Location = New System.Drawing.Point(944, 12)
        btnSegar.Margin = New System.Windows.Forms.Padding(6)
        btnSegar.Name = "btnSegar"
        btnSegar.Size = New System.Drawing.Size(140, 96)
        btnSegar.TabIndex = 4
        btnSegar.Text = "🔄 SEGARKAN"
        btnSegar.UseVisualStyleBackColor = False
        '
        'papan
        '
        papan.AutoScroll = True
        papan.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        papan.Controls.Add(lblKosong)
        papan.Dock = System.Windows.Forms.DockStyle.Fill
        papan.Location = New System.Drawing.Point(0, 208)
        papan.Name = "papan"
        papan.Padding = New System.Windows.Forms.Padding(10)
        papan.Size = New System.Drawing.Size(1100, 492)
        papan.TabIndex = 2
        '
        'lblKosong
        '
        lblKosong.AutoSize = True
        lblKosong.Font = New System.Drawing.Font("Segoe UI", 11.0F)
        lblKosong.ForeColor = System.Drawing.Color.FromArgb(144, 164, 174)
        lblKosong.Location = New System.Drawing.Point(13, 10)
        lblKosong.Name = "lblKosong"
        lblKosong.Size = New System.Drawing.Size(392, 20)
        lblKosong.TabIndex = 0
        lblKosong.Text = "Belum ada misi yang ditugaskan kepadamu. Santai dulu di markas."
        lblKosong.Visible = False
        '
        'AgenPanel
        '
        AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        Controls.Add(papan)
        Controls.Add(barisKpi)
        Controls.Add(header)
        Dock = System.Windows.Forms.DockStyle.Fill
        Name = "AgenPanel"
        Size = New System.Drawing.Size(1100, 700)
        header.ResumeLayout(False)
        header.PerformLayout()
        CType(picAvatar, System.ComponentModel.ISupportInitialize).EndInit()
        barisKpi.ResumeLayout(False)
        papan.ResumeLayout(False)
        papan.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents header As BIKA.GamePanel
    Friend WithEvents picAvatar As System.Windows.Forms.PictureBox
    Friend WithEvents lblNama As System.Windows.Forms.Label
    Friend WithEvents lblPeran As System.Windows.Forms.Label
    Friend WithEvents barisKpi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents kTotal As BIKA.KpiCard
    Friend WithEvents kAktif As BIKA.KpiCard
    Friend WithEvents kContain As BIKA.KpiCard
    Friend WithEvents kDeath As BIKA.KpiCard
    Friend WithEvents btnSegar As System.Windows.Forms.Button
    Friend WithEvents papan As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents lblKosong As System.Windows.Forms.Label
End Class
