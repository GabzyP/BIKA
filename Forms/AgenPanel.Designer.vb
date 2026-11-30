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
        header = New GamePanel()
        picAvatar = New PictureBox()
        lblNama = New Label()
        lblPeran = New Label()
        barisKpi = New FlowLayoutPanel()
        kTotal = New KpiCard()
        kAktif = New KpiCard()
        kContain = New KpiCard()
        kDeath = New KpiCard()
        btnSegar = New Button()
        papan = New FlowLayoutPanel()
        lblKosong = New Label()
        header.SuspendLayout()
        CType(picAvatar, ComponentModel.ISupportInitialize).BeginInit()
        barisKpi.SuspendLayout()
        papan.SuspendLayout()
        SuspendLayout()
        ' 
        ' header
        ' 
        header.BackColor = Color.FromArgb(CByte(24), CByte(33), CByte(39))
        header.Controls.Add(picAvatar)
        header.Controls.Add(lblNama)
        header.Controls.Add(lblPeran)
        header.Dock = DockStyle.Top
        header.Location = New Point(0, 0)
        header.Margin = New Padding(4)
        header.Name = "header"
        header.Radius = 0
        header.Size = New Size(2101, 129)
        header.TabIndex = 0
        header.TebalBorder = 1F
        header.WarnaBorder = Color.FromArgb(CByte(55), CByte(71), CByte(79))
        ' 
        ' picAvatar
        ' 
        picAvatar.BackColor = Color.FromArgb(CByte(34), CByte(46), CByte(53))
        picAvatar.Location = New Point(24, 16)
        picAvatar.Margin = New Padding(4)
        picAvatar.Name = "picAvatar"
        picAvatar.Size = New Size(96, 96)
        picAvatar.SizeMode = PictureBoxSizeMode.Zoom
        picAvatar.TabIndex = 0
        picAvatar.TabStop = False
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.BackColor = Color.Transparent
        lblNama.Font = New Font("Segoe UI", 17F, FontStyle.Bold)
        lblNama.ForeColor = Color.FromArgb(CByte(236), CByte(239), CByte(241))
        lblNama.Location = New Point(138, 21)
        lblNama.Margin = New Padding(4, 0, 4, 0)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(192, 46)
        lblNama.TabIndex = 1
        lblNama.Text = "Agen BIKA"
        ' 
        ' lblPeran
        ' 
        lblPeran.AutoSize = True
        lblPeran.BackColor = Color.Transparent
        lblPeran.Font = New Font("Segoe UI", 9.5F)
        lblPeran.ForeColor = Color.FromArgb(CByte(0), CByte(229), CByte(197))
        lblPeran.Location = New Point(141, 72)
        lblPeran.Margin = New Padding(4, 0, 4, 0)
        lblPeran.Name = "lblPeran"
        lblPeran.Size = New Size(328, 25)
        lblPeran.TabIndex = 2
        lblPeran.Text = "AGEN LAPANGAN  •  Dek Misi Pribadi"
        ' 
        ' barisKpi
        ' 
        barisKpi.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        barisKpi.Controls.Add(kTotal)
        barisKpi.Controls.Add(kAktif)
        barisKpi.Controls.Add(kContain)
        barisKpi.Controls.Add(kDeath)
        barisKpi.Controls.Add(btnSegar)
        barisKpi.Dock = DockStyle.Top
        barisKpi.Location = New Point(0, 129)
        barisKpi.Margin = New Padding(4)
        barisKpi.Name = "barisKpi"
        barisKpi.Padding = New Padding(15, 9, 15, 9)
        barisKpi.Size = New Size(2101, 183)
        barisKpi.TabIndex = 1
        barisKpi.WrapContents = False
        ' 
        ' kTotal
        ' 
        kTotal.BackColor = Color.FromArgb(CByte(24), CByte(33), CByte(39))
        kTotal.Location = New Point(24, 18)
        kTotal.Margin = New Padding(9)
        kTotal.Name = "kTotal"
        kTotal.Padding = New Padding(24, 18, 21, 15)
        kTotal.Radius = 12
        kTotal.Size = New Size(330, 144)
        kTotal.TabIndex = 0
        kTotal.TebalBorder = 1F
        kTotal.WarnaBorder = Color.FromArgb(CByte(55), CByte(71), CByte(79))
        ' 
        ' kAktif
        ' 
        kAktif.BackColor = Color.FromArgb(CByte(24), CByte(33), CByte(39))
        kAktif.Location = New Point(372, 18)
        kAktif.Margin = New Padding(9)
        kAktif.Name = "kAktif"
        kAktif.Padding = New Padding(24, 18, 21, 15)
        kAktif.Radius = 12
        kAktif.Size = New Size(330, 144)
        kAktif.TabIndex = 1
        kAktif.TebalBorder = 1F
        kAktif.WarnaBorder = Color.FromArgb(CByte(55), CByte(71), CByte(79))
        ' 
        ' kContain
        ' 
        kContain.BackColor = Color.FromArgb(CByte(24), CByte(33), CByte(39))
        kContain.Location = New Point(720, 18)
        kContain.Margin = New Padding(9)
        kContain.Name = "kContain"
        kContain.Padding = New Padding(24, 18, 21, 15)
        kContain.Radius = 12
        kContain.Size = New Size(330, 144)
        kContain.TabIndex = 2
        kContain.TebalBorder = 1F
        kContain.WarnaBorder = Color.FromArgb(CByte(55), CByte(71), CByte(79))
        ' 
        ' kDeath
        ' 
        kDeath.BackColor = Color.FromArgb(CByte(24), CByte(33), CByte(39))
        kDeath.Location = New Point(1068, 18)
        kDeath.Margin = New Padding(9)
        kDeath.Name = "kDeath"
        kDeath.Padding = New Padding(24, 18, 21, 15)
        kDeath.Radius = 12
        kDeath.Size = New Size(330, 144)
        kDeath.TabIndex = 3
        kDeath.TebalBorder = 1F
        kDeath.WarnaBorder = Color.FromArgb(CByte(55), CByte(71), CByte(79))
        ' 
        ' btnSegar
        ' 
        btnSegar.BackColor = Color.FromArgb(CByte(0), CByte(77), CByte(64))
        btnSegar.Cursor = Cursors.Hand
        btnSegar.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(229), CByte(197))
        btnSegar.FlatAppearance.BorderSize = 2
        btnSegar.FlatStyle = FlatStyle.Flat
        btnSegar.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnSegar.ForeColor = Color.FromArgb(CByte(0), CByte(229), CByte(197))
        btnSegar.Location = New Point(1416, 18)
        btnSegar.Margin = New Padding(9)
        btnSegar.Name = "btnSegar"
        btnSegar.Size = New Size(183, 144)
        btnSegar.TabIndex = 4
        btnSegar.Text = "🔄 SEGARKAN"
        btnSegar.UseVisualStyleBackColor = False
        ' 
        ' papan
        ' 
        papan.AutoScroll = True
        papan.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        papan.Controls.Add(lblKosong)
        papan.Dock = DockStyle.Fill
        papan.Location = New Point(0, 312)
        papan.Margin = New Padding(4)
        papan.Name = "papan"
        papan.Padding = New Padding(15)
        papan.Size = New Size(2101, 198)
        papan.TabIndex = 2
        ' 
        ' lblKosong
        ' 
        lblKosong.AutoSize = True
        lblKosong.Font = New Font("Segoe UI", 11F)
        lblKosong.ForeColor = Color.FromArgb(CByte(144), CByte(164), CByte(174))
        lblKosong.Location = New Point(19, 15)
        lblKosong.Margin = New Padding(4, 0, 4, 0)
        lblKosong.Name = "lblKosong"
        lblKosong.Size = New Size(651, 30)
        lblKosong.TabIndex = 0
        lblKosong.Text = "Belum ada misi yang ditugaskan kepadamu. Santai dulu di markas."
        lblKosong.Visible = False
        ' 
        ' AgenPanel
        ' 
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        Controls.Add(papan)
        Controls.Add(barisKpi)
        Controls.Add(header)
        Margin = New Padding(4)
        Name = "AgenPanel"
        Size = New Size(2101, 510)
        header.ResumeLayout(False)
        header.PerformLayout()
        CType(picAvatar, ComponentModel.ISupportInitialize).EndInit()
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
