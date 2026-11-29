<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MissionBoardPanel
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
        barTop = New BIKA.GamePanel()
        flBar = New System.Windows.Forms.FlowLayoutPanel()
        lblCari = New System.Windows.Forms.Label()
        tCari = New System.Windows.Forms.TextBox()
        cStatus = New System.Windows.Forms.ComboBox()
        cTier = New System.Windows.Forms.ComboBox()
        chkAktif = New System.Windows.Forms.CheckBox()
        btnSegar = New System.Windows.Forms.Button()
        btnTugas = New System.Windows.Forms.Button()
        btnBatal = New System.Windows.Forms.Button()
        papan = New System.Windows.Forms.FlowLayoutPanel()
        lblKosong = New System.Windows.Forms.Label()
        barTop.SuspendLayout()
        flBar.SuspendLayout()
        papan.SuspendLayout()
        SuspendLayout()
        '
        'barTop
        '
        barTop.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        barTop.Controls.Add(flBar)
        barTop.Dock = System.Windows.Forms.DockStyle.Top
        barTop.Location = New System.Drawing.Point(0, 0)
        barTop.Name = "barTop"
        barTop.Radius = 0
        barTop.Size = New System.Drawing.Size(1000, 58)
        barTop.TabIndex = 0
        barTop.TebalBorder = 1.0F
        barTop.WarnaBorder = System.Drawing.Color.FromArgb(55, 71, 79)
        '
        'flBar
        '
        flBar.BackColor = System.Drawing.Color.Transparent
        flBar.Controls.Add(lblCari)
        flBar.Controls.Add(tCari)
        flBar.Controls.Add(cStatus)
        flBar.Controls.Add(cTier)
        flBar.Controls.Add(chkAktif)
        flBar.Controls.Add(btnSegar)
        flBar.Controls.Add(btnTugas)
        flBar.Controls.Add(btnBatal)
        flBar.Dock = System.Windows.Forms.DockStyle.Fill
        flBar.Location = New System.Drawing.Point(0, 0)
        flBar.Name = "flBar"
        flBar.Padding = New System.Windows.Forms.Padding(10)
        flBar.Size = New System.Drawing.Size(1000, 58)
        flBar.TabIndex = 0
        '
        'lblCari
        '
        lblCari.AutoSize = True
        lblCari.BackColor = System.Drawing.Color.Transparent
        lblCari.Font = New System.Drawing.Font("Segoe UI", 9.0F, System.Drawing.FontStyle.Bold)
        lblCari.ForeColor = System.Drawing.Color.FromArgb(144, 164, 174)
        lblCari.Location = New System.Drawing.Point(12, 18)
        lblCari.Margin = New System.Windows.Forms.Padding(2, 8, 2, 4)
        lblCari.Name = "lblCari"
        lblCari.Size = New System.Drawing.Size(35, 15)
        lblCari.TabIndex = 0
        lblCari.Text = "CARI"
        '
        'tCari
        '
        tCari.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        tCari.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        tCari.Font = New System.Drawing.Font("Segoe UI", 10.0F)
        tCari.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        tCari.Location = New System.Drawing.Point(53, 14)
        tCari.Margin = New System.Windows.Forms.Padding(4)
        tCari.Name = "tCari"
        tCari.Size = New System.Drawing.Size(220, 25)
        tCari.TabIndex = 1
        '
        'cStatus
        '
        cStatus.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        cStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        cStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        cStatus.Font = New System.Drawing.Font("Segoe UI", 10.0F)
        cStatus.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        cStatus.FormattingEnabled = True
        cStatus.Location = New System.Drawing.Point(281, 14)
        cStatus.Margin = New System.Windows.Forms.Padding(4)
        cStatus.Name = "cStatus"
        cStatus.Size = New System.Drawing.Size(140, 25)
        cStatus.TabIndex = 2
        '
        'cTier
        '
        cTier.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        cTier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        cTier.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        cTier.Font = New System.Drawing.Font("Segoe UI", 10.0F)
        cTier.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        cTier.FormattingEnabled = True
        cTier.Location = New System.Drawing.Point(429, 14)
        cTier.Margin = New System.Windows.Forms.Padding(4)
        cTier.Name = "cTier"
        cTier.Size = New System.Drawing.Size(90, 25)
        cTier.TabIndex = 3
        '
        'chkAktif
        '
        chkAktif.AutoSize = True
        chkAktif.Checked = True
        chkAktif.CheckState = System.Windows.Forms.CheckState.Checked
        chkAktif.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        chkAktif.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        chkAktif.Location = New System.Drawing.Point(527, 18)
        chkAktif.Margin = New System.Windows.Forms.Padding(8, 8, 4, 4)
        chkAktif.Name = "chkAktif"
        chkAktif.Size = New System.Drawing.Size(128, 21)
        chkAktif.TabIndex = 4
        chkAktif.Text = "Belum selesai saja"
        chkAktif.UseVisualStyleBackColor = True
        '
        'btnSegar
        '
        btnSegar.AutoSize = True
        btnSegar.BackColor = System.Drawing.Color.FromArgb(0, 77, 64)
        btnSegar.Cursor = System.Windows.Forms.Cursors.Hand
        btnSegar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnSegar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnSegar.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnSegar.ForeColor = System.Drawing.Color.FromArgb(0, 229, 197)
        btnSegar.Location = New System.Drawing.Point(663, 14)
        btnSegar.Margin = New System.Windows.Forms.Padding(4)
        btnSegar.Name = "btnSegar"
        btnSegar.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnSegar.Size = New System.Drawing.Size(95, 29)
        btnSegar.TabIndex = 5
        btnSegar.Text = "SEGARKAN"
        btnSegar.UseVisualStyleBackColor = False
        '
        'btnTugas
        '
        btnTugas.AutoSize = True
        btnTugas.BackColor = System.Drawing.Color.FromArgb(34, 46, 53)
        btnTugas.Cursor = System.Windows.Forms.Cursors.Hand
        btnTugas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(55, 71, 79)
        btnTugas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnTugas.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnTugas.ForeColor = System.Drawing.Color.FromArgb(236, 239, 241)
        btnTugas.Location = New System.Drawing.Point(766, 14)
        btnTugas.Margin = New System.Windows.Forms.Padding(4)
        btnTugas.Name = "btnTugas"
        btnTugas.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnTugas.Size = New System.Drawing.Size(145, 29)
        btnTugas.TabIndex = 6
        btnTugas.Text = "TUGASKAN / ULANG"
        btnTugas.UseVisualStyleBackColor = False
        '
        'btnBatal
        '
        btnBatal.AutoSize = True
        btnBatal.BackColor = System.Drawing.Color.FromArgb(62, 32, 32)
        btnBatal.Cursor = System.Windows.Forms.Cursors.Hand
        btnBatal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(239, 83, 80)
        btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnBatal.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnBatal.ForeColor = System.Drawing.Color.FromArgb(255, 205, 210)
        btnBatal.Location = New System.Drawing.Point(919, 14)
        btnBatal.Margin = New System.Windows.Forms.Padding(4)
        btnBatal.Name = "btnBatal"
        btnBatal.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        btnBatal.Size = New System.Drawing.Size(130, 29)
        btnBatal.TabIndex = 7
        btnBatal.Text = "BATALKAN (ADMIN)"
        btnBatal.UseVisualStyleBackColor = False
        '
        'papan
        '
        papan.AutoScroll = True
        papan.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        papan.Controls.Add(lblKosong)
        papan.Dock = System.Windows.Forms.DockStyle.Fill
        papan.Location = New System.Drawing.Point(0, 58)
        papan.Name = "papan"
        papan.Padding = New System.Windows.Forms.Padding(10)
        papan.Size = New System.Drawing.Size(1000, 542)
        papan.TabIndex = 1
        '
        'lblKosong
        '
        lblKosong.AutoSize = True
        lblKosong.Font = New System.Drawing.Font("Segoe UI", 11.0F)
        lblKosong.ForeColor = System.Drawing.Color.FromArgb(144, 164, 174)
        lblKosong.Location = New System.Drawing.Point(13, 10)
        lblKosong.Name = "lblKosong"
        lblKosong.Size = New System.Drawing.Size(442, 20)
        lblKosong.TabIndex = 0
        lblKosong.Text = "Tidak ada misi yang cocok. Coba longgarkan filter, atau buat laporan baru."
        lblKosong.Visible = False
        '
        'MissionBoardPanel
        '
        AutoScaleDimensions = New System.Drawing.SizeF(7.0F, 15.0F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        Controls.Add(papan)
        Controls.Add(barTop)
        Name = "MissionBoardPanel"
        Size = New System.Drawing.Size(1000, 600)
        barTop.ResumeLayout(False)
        flBar.ResumeLayout(False)
        flBar.PerformLayout()
        papan.ResumeLayout(False)
        papan.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents barTop As BIKA.GamePanel
    Friend WithEvents flBar As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents lblCari As System.Windows.Forms.Label
    Friend WithEvents tCari As System.Windows.Forms.TextBox
    Friend WithEvents cStatus As System.Windows.Forms.ComboBox
    Friend WithEvents cTier As System.Windows.Forms.ComboBox
    Friend WithEvents chkAktif As System.Windows.Forms.CheckBox
    Friend WithEvents btnSegar As System.Windows.Forms.Button
    Friend WithEvents btnTugas As System.Windows.Forms.Button
    Friend WithEvents btnBatal As System.Windows.Forms.Button
    Friend WithEvents papan As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents lblKosong As System.Windows.Forms.Label
End Class
