<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ResultDialog
    Inherits System.Windows.Forms.Form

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
        Me.lblHeader = New System.Windows.Forms.Label()
        Me.pnlBody = New System.Windows.Forms.Panel()
        Me.chkOk = New ReaLTaiizor.Controls.CrownCheckBox()
        Me.lblLawan = New System.Windows.Forms.Label()
        Me.tLawan = New ReaLTaiizor.Controls.NightTextBox()
        Me.chkTangkap = New ReaLTaiizor.Controls.CrownCheckBox()
        Me.lblNama = New System.Windows.Forms.Label()
        Me.tNama = New ReaLTaiizor.Controls.NightTextBox()
        Me.lblSifat = New System.Windows.Forms.Label()
        Me.cSifat = New System.Windows.Forms.ComboBox()
        Me.lblKond = New System.Windows.Forms.Label()
        Me.cKond = New System.Windows.Forms.ComboBox()
        Me.lblCat = New System.Windows.Forms.Label()
        Me.tCat = New ReaLTaiizor.Controls.NightTextBox()
        Me.lblRingkas = New System.Windows.Forms.Label()
        Me.pnlFoot = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnSimpan = New ReaLTaiizor.Controls.CyberButton()
        Me.btnBatal = New ReaLTaiizor.Controls.CyberButton()
        Me.pnlTop.SuspendLayout()
        Me.pnlBody.SuspendLayout()
        Me.pnlFoot.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlTop.Controls.Add(Me.lblHeader)
        Me.pnlTop.Controls.Add(Me.pnlTopAccent)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(624, 48)
        Me.pnlTop.TabIndex = 0
        '
        'pnlTopAccent
        '
        Me.pnlTopAccent.BackColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pnlTopAccent.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlTopAccent.Location = New System.Drawing.Point(0, 46)
        Me.pnlTopAccent.Name = "pnlTopAccent"
        Me.pnlTopAccent.Size = New System.Drawing.Size(624, 2)
        Me.pnlTopAccent.TabIndex = 0
        '
        'lblHeader
        '
        Me.lblHeader.AutoSize = True
        Me.lblHeader.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeader.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.lblHeader.Location = New System.Drawing.Point(16, 13)
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(220, 20)
        Me.lblHeader.TabIndex = 1
        Me.lblHeader.Text = "LAPORAN HASIL MISI FINAL"
        '
        'pnlBody
        '
        Me.pnlBody.AutoScroll = True
        Me.pnlBody.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.pnlBody.Controls.Add(Me.lblRingkas)
        Me.pnlBody.Controls.Add(Me.tCat)
        Me.pnlBody.Controls.Add(Me.lblCat)
        Me.pnlBody.Controls.Add(Me.cKond)
        Me.pnlBody.Controls.Add(Me.lblKond)
        Me.pnlBody.Controls.Add(Me.cSifat)
        Me.pnlBody.Controls.Add(Me.lblSifat)
        Me.pnlBody.Controls.Add(Me.tNama)
        Me.pnlBody.Controls.Add(Me.lblNama)
        Me.pnlBody.Controls.Add(Me.chkTangkap)
        Me.pnlBody.Controls.Add(Me.tLawan)
        Me.pnlBody.Controls.Add(Me.lblLawan)
        Me.pnlBody.Controls.Add(Me.chkOk)
        Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBody.Location = New System.Drawing.Point(0, 48)
        Me.pnlBody.Name = "pnlBody"
        Me.pnlBody.Padding = New System.Windows.Forms.Padding(20)
        Me.pnlBody.Size = New System.Drawing.Size(624, 574)
        Me.pnlBody.TabIndex = 1
        '
        'chkOk
        '
        Me.chkOk.AutoSize = True
        Me.chkOk.BackColor = System.Drawing.Color.Transparent
        Me.chkOk.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.chkOk.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.chkOk.Location = New System.Drawing.Point(20, 14)
        Me.chkOk.Name = "chkOk"
        Me.chkOk.Size = New System.Drawing.Size(260, 21)
        Me.chkOk.TabIndex = 0
        Me.chkOk.Text = "Misi berhasil (entitas dikalahkan)"
        '
        'lblLawan
        '
        Me.lblLawan.AutoSize = True
        Me.lblLawan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblLawan.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblLawan.Location = New System.Drawing.Point(20, 46)
        Me.lblLawan.Name = "lblLawan"
        Me.lblLawan.Size = New System.Drawing.Size(140, 15)
        Me.lblLawan.TabIndex = 1
        Me.lblLawan.Text = "Entitas yang dilawan"
        '
        'tLawan
        '
        Me.tLawan.ActiveBorderColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.tLawan.BaseBackColor = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.tLawan.ColorBordersOnEnter = True
        Me.tLawan.DisableBorderColor = System.Drawing.Color.FromArgb(48, 63, 80)
        Me.tLawan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.tLawan.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tLawan.Location = New System.Drawing.Point(20, 66)
        Me.tLawan.Name = "tLawan"
        Me.tLawan.Size = New System.Drawing.Size(570, 36)
        Me.tLawan.TabIndex = 2
        Me.tLawan.Watermark = "Nama / jenis entitas yang dilawan..."
        Me.tLawan.WatermarkColor = System.Drawing.Color.FromArgb(148, 163, 184)
        '
        'chkTangkap
        '
        Me.chkTangkap.AutoSize = True
        Me.chkTangkap.BackColor = System.Drawing.Color.Transparent
        Me.chkTangkap.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.chkTangkap.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.chkTangkap.Location = New System.Drawing.Point(20, 114)
        Me.chkTangkap.Name = "chkTangkap"
        Me.chkTangkap.Size = New System.Drawing.Size(210, 21)
        Me.chkTangkap.TabIndex = 3
        Me.chkTangkap.Text = "Entitas berhasil ditangkap"
        '
        'lblNama
        '
        Me.lblNama.AutoSize = True
        Me.lblNama.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblNama.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblNama.Location = New System.Drawing.Point(20, 146)
        Me.lblNama.Name = "lblNama"
        Me.lblNama.Size = New System.Drawing.Size(170, 15)
        Me.lblNama.TabIndex = 4
        Me.lblNama.Text = "Nama entitas yang ditangkap"
        '
        'tNama
        '
        Me.tNama.ActiveBorderColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.tNama.BaseBackColor = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.tNama.ColorBordersOnEnter = True
        Me.tNama.DisableBorderColor = System.Drawing.Color.FromArgb(48, 63, 80)
        Me.tNama.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.tNama.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tNama.Location = New System.Drawing.Point(20, 166)
        Me.tNama.Name = "tNama"
        Me.tNama.Size = New System.Drawing.Size(570, 36)
        Me.tNama.TabIndex = 5
        Me.tNama.Watermark = "Kosongkan bila tidak ditangkap..."
        Me.tNama.WatermarkColor = System.Drawing.Color.FromArgb(148, 163, 184)
        '
        'lblSifat
        '
        Me.lblSifat.AutoSize = True
        Me.lblSifat.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSifat.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblSifat.Location = New System.Drawing.Point(20, 214)
        Me.lblSifat.Name = "lblSifat"
        Me.lblSifat.Size = New System.Drawing.Size(190, 15)
        Me.lblSifat.TabIndex = 6
        Me.lblSifat.Text = "Klasifikasi entitas tertangkap"
        '
        'cSifat
        '
        Me.cSifat.BackColor = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.cSifat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cSifat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cSifat.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cSifat.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.cSifat.Location = New System.Drawing.Point(20, 234)
        Me.cSifat.Name = "cSifat"
        Me.cSifat.Size = New System.Drawing.Size(570, 25)
        Me.cSifat.TabIndex = 7
        '
        'lblKond
        '
        Me.lblKond.AutoSize = True
        Me.lblKond.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKond.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblKond.Location = New System.Drawing.Point(20, 270)
        Me.lblKond.Name = "lblKond"
        Me.lblKond.Size = New System.Drawing.Size(170, 15)
        Me.lblKond.TabIndex = 8
        Me.lblKond.Text = "Kondisi agen setelah misi"
        '
        'cKond
        '
        Me.cKond.BackColor = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.cKond.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cKond.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cKond.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cKond.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.cKond.Location = New System.Drawing.Point(20, 290)
        Me.cKond.Name = "cKond"
        Me.cKond.Size = New System.Drawing.Size(570, 25)
        Me.cKond.TabIndex = 9
        '
        'lblCat
        '
        Me.lblCat.AutoSize = True
        Me.lblCat.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCat.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblCat.Location = New System.Drawing.Point(20, 326)
        Me.lblCat.Name = "lblCat"
        Me.lblCat.Size = New System.Drawing.Size(120, 15)
        Me.lblCat.TabIndex = 10
        Me.lblCat.Text = "Catatan lapangan"
        '
        'tCat
        '
        Me.tCat.ActiveBorderColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.tCat.BaseBackColor = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.tCat.ColorBordersOnEnter = True
        Me.tCat.DisableBorderColor = System.Drawing.Color.FromArgb(48, 63, 80)
        Me.tCat.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.tCat.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tCat.Location = New System.Drawing.Point(20, 346)
        Me.tCat.Name = "tCat"
        Me.tCat.Size = New System.Drawing.Size(570, 36)
        Me.tCat.TabIndex = 11
        Me.tCat.Watermark = "Catatan tambahan di lapangan..."
        Me.tCat.WatermarkColor = System.Drawing.Color.FromArgb(148, 163, 184)
        '
        'lblRingkas
        '
        Me.lblRingkas.AutoSize = True
        Me.lblRingkas.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.lblRingkas.Font = New System.Drawing.Font("Consolas", 9.0!)
        Me.lblRingkas.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.lblRingkas.Location = New System.Drawing.Point(20, 396)
        Me.lblRingkas.MaximumSize = New System.Drawing.Size(570, 0)
        Me.lblRingkas.Name = "lblRingkas"
        Me.lblRingkas.Padding = New System.Windows.Forms.Padding(10)
        Me.lblRingkas.Size = New System.Drawing.Size(120, 35)
        Me.lblRingkas.TabIndex = 12
        Me.lblRingkas.Text = "Ringkasan..."
        '
        'pnlFoot
        '
        Me.pnlFoot.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlFoot.Controls.Add(Me.btnSimpan)
        Me.pnlFoot.Controls.Add(Me.btnBatal)
        Me.pnlFoot.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlFoot.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
        Me.pnlFoot.Location = New System.Drawing.Point(0, 622)
        Me.pnlFoot.Name = "pnlFoot"
        Me.pnlFoot.Padding = New System.Windows.Forms.Padding(16, 10, 16, 10)
        Me.pnlFoot.Size = New System.Drawing.Size(624, 58)
        Me.pnlFoot.TabIndex = 2
        '
        'btnSimpan
        '
        Me.btnSimpan.ColorBackground = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnSimpan.ColorBackground_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnSimpan.ColorBackground_2 = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.btnSimpan.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnSimpan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSimpan.ForeColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.btnSimpan.Margin = New System.Windows.Forms.Padding(6, 4, 4, 4)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Rounding = True
        Me.btnSimpan.RoundingInt = 6
        Me.btnSimpan.Size = New System.Drawing.Size(120, 36)
        Me.btnSimpan.TabIndex = 0
        Me.btnSimpan.TextButton = "SIMPAN"
        '
        'btnBatal
        '
        Me.btnBatal.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnBatal.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnBatal.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnBatal.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnBatal.ColorPen_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnBatal.ColorPen_2 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnBatal.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnBatal.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnBatal.Margin = New System.Windows.Forms.Padding(4)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Rounding = True
        Me.btnBatal.RoundingInt = 6
        Me.btnBatal.Size = New System.Drawing.Size(110, 36)
        Me.btnBatal.TabIndex = 1
        Me.btnBatal.TextButton = "BATAL"
        '
        'ResultDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.ClientSize = New System.Drawing.Size(624, 680)
        Me.Controls.Add(Me.pnlBody)
        Me.Controls.Add(Me.pnlFoot)
        Me.Controls.Add(Me.pnlTop)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ResultDialog"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Laporan Hasil Misi"
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.pnlBody.ResumeLayout(False)
        Me.pnlBody.PerformLayout()
        Me.pnlFoot.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents pnlTopAccent As System.Windows.Forms.Panel
    Friend WithEvents lblHeader As System.Windows.Forms.Label
    Friend WithEvents pnlBody As System.Windows.Forms.Panel
    Friend WithEvents chkOk As ReaLTaiizor.Controls.CrownCheckBox
    Friend WithEvents lblLawan As System.Windows.Forms.Label
    Friend WithEvents tLawan As ReaLTaiizor.Controls.NightTextBox
    Friend WithEvents chkTangkap As ReaLTaiizor.Controls.CrownCheckBox
    Friend WithEvents lblNama As System.Windows.Forms.Label
    Friend WithEvents tNama As ReaLTaiizor.Controls.NightTextBox
    Friend WithEvents lblSifat As System.Windows.Forms.Label
    Friend WithEvents cSifat As System.Windows.Forms.ComboBox
    Friend WithEvents lblKond As System.Windows.Forms.Label
    Friend WithEvents cKond As System.Windows.Forms.ComboBox
    Friend WithEvents lblCat As System.Windows.Forms.Label
    Friend WithEvents tCat As ReaLTaiizor.Controls.NightTextBox
    Friend WithEvents lblRingkas As System.Windows.Forms.Label
    Friend WithEvents pnlFoot As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnSimpan As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnBatal As ReaLTaiizor.Controls.CyberButton
End Class
