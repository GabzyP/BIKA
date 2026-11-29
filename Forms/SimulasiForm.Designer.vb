<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SimulasiForm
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
        Me.components = New System.ComponentModel.Container()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.pnlTopAccent = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblWaktu = New System.Windows.Forms.Label()
        Me.pnlMain = New System.Windows.Forms.Panel()
        Me.lblResTitle = New System.Windows.Forms.Label()
        Me.pbRes = New ReaLTaiizor.Controls.CyberProgressBar()
        Me.lblSegelTitle = New System.Windows.Forms.Label()
        Me.pbSegel = New ReaLTaiizor.Controls.CyberProgressBar()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblAksiTitle = New System.Windows.Forms.Label()
        Me.flAksi = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblLogTitle = New System.Windows.Forms.Label()
        Me.lstLog = New System.Windows.Forms.ListBox()
        Me.pnlBottom = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnMulai = New ReaLTaiizor.Controls.CyberButton()
        Me.btnFinal = New ReaLTaiizor.Controls.CyberButton()
        Me.tm = New System.Windows.Forms.Timer(Me.components)
        Me.pnlTop.SuspendLayout()
        Me.pnlMain.SuspendLayout()
        Me.pnlBottom.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlTop.Controls.Add(Me.lblWaktu)
        Me.pnlTop.Controls.Add(Me.lblTitle)
        Me.pnlTop.Controls.Add(Me.pnlTopAccent)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(924, 56)
        Me.pnlTop.TabIndex = 0
        '
        'pnlTopAccent
        '
        Me.pnlTopAccent.BackColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pnlTopAccent.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlTopAccent.Location = New System.Drawing.Point(0, 54)
        Me.pnlTopAccent.Name = "pnlTopAccent"
        Me.pnlTopAccent.Size = New System.Drawing.Size(924, 2)
        Me.pnlTopAccent.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.lblTitle.Location = New System.Drawing.Point(18, 16)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(200, 21)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "SIMULASI MISI LAPANGAN"
        '
        'lblWaktu
        '
        Me.lblWaktu.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblWaktu.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblWaktu.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.lblWaktu.Location = New System.Drawing.Point(560, 16)
        Me.lblWaktu.Name = "lblWaktu"
        Me.lblWaktu.Size = New System.Drawing.Size(344, 24)
        Me.lblWaktu.TabIndex = 2
        Me.lblWaktu.Text = "Waktu: -"
        Me.lblWaktu.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnlMain
        '
        Me.pnlMain.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.pnlMain.Controls.Add(Me.lstLog)
        Me.pnlMain.Controls.Add(Me.lblLogTitle)
        Me.pnlMain.Controls.Add(Me.flAksi)
        Me.pnlMain.Controls.Add(Me.lblAksiTitle)
        Me.pnlMain.Controls.Add(Me.lblStatus)
        Me.pnlMain.Controls.Add(Me.pbSegel)
        Me.pnlMain.Controls.Add(Me.lblSegelTitle)
        Me.pnlMain.Controls.Add(Me.pbRes)
        Me.pnlMain.Controls.Add(Me.lblResTitle)
        Me.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMain.Location = New System.Drawing.Point(0, 56)
        Me.pnlMain.Name = "pnlMain"
        Me.pnlMain.Padding = New System.Windows.Forms.Padding(20)
        Me.pnlMain.Size = New System.Drawing.Size(924, 600)
        Me.pnlMain.TabIndex = 1
        '
        'lblResTitle
        '
        Me.lblResTitle.AutoSize = True
        Me.lblResTitle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblResTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.lblResTitle.Location = New System.Drawing.Point(20, 14)
        Me.lblResTitle.Name = "lblResTitle"
        Me.lblResTitle.Size = New System.Drawing.Size(260, 17)
        Me.lblResTitle.TabIndex = 0
        Me.lblResTitle.Text = "Perlawanan entitas (turun = menang):"
        '
        'pbRes
        '
        Me.pbRes.BackColor = System.Drawing.Color.Transparent
        Me.pbRes.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.pbRes.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.pbRes.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.pbRes.ColorBackground_Pen = System.Drawing.Color.FromArgb(48, 63, 80)
        Me.pbRes.ColorBackground_Value_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pbRes.ColorBackground_Value_2 = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.pbRes.ColorProgressBar = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pbRes.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pbRes.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.pbRes.Location = New System.Drawing.Point(20, 36)
        Me.pbRes.Maximum = 100
        Me.pbRes.Minimum = 0
        Me.pbRes.Name = "pbRes"
        Me.pbRes.ProgressText = True
        Me.pbRes.Rounding = True
        Me.pbRes.RoundingInt = 6
        Me.pbRes.Size = New System.Drawing.Size(880, 28)
        Me.pbRes.TabIndex = 1
        Me.pbRes.Value = 100
        '
        'lblSegelTitle
        '
        Me.lblSegelTitle.AutoSize = True
        Me.lblSegelTitle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSegelTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.lblSegelTitle.Location = New System.Drawing.Point(20, 76)
        Me.lblSegelTitle.Name = "lblSegelTitle"
        Me.lblSegelTitle.Size = New System.Drawing.Size(220, 17)
        Me.lblSegelTitle.TabIndex = 2
        Me.lblSegelTitle.Text = "Meteran Segel (turun otomatis):"
        '
        'pbSegel
        '
        Me.pbSegel.BackColor = System.Drawing.Color.Transparent
        Me.pbSegel.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.pbSegel.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.pbSegel.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.pbSegel.ColorBackground_Pen = System.Drawing.Color.FromArgb(48, 63, 80)
        Me.pbSegel.ColorBackground_Value_1 = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.pbSegel.ColorBackground_Value_2 = System.Drawing.Color.FromArgb(217, 119, 6)
        Me.pbSegel.ColorProgressBar = System.Drawing.Color.FromArgb(245, 158, 11)
        Me.pbSegel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pbSegel.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.pbSegel.Location = New System.Drawing.Point(20, 98)
        Me.pbSegel.Maximum = 100
        Me.pbSegel.Minimum = 0
        Me.pbSegel.Name = "pbSegel"
        Me.pbSegel.ProgressText = True
        Me.pbSegel.Rounding = True
        Me.pbSegel.RoundingInt = 6
        Me.pbSegel.Size = New System.Drawing.Size(880, 28)
        Me.pbSegel.TabIndex = 3
        Me.pbSegel.Value = 100
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.lblStatus.Location = New System.Drawing.Point(20, 140)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(320, 19)
        Me.lblStatus.TabIndex = 4
        Me.lblStatus.Text = "Tekan MULAI untuk menjalankan simulasi."
        '
        'lblAksiTitle
        '
        Me.lblAksiTitle.AutoSize = True
        Me.lblAksiTitle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblAksiTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblAksiTitle.Location = New System.Drawing.Point(20, 174)
        Me.lblAksiTitle.Name = "lblAksiTitle"
        Me.lblAksiTitle.Size = New System.Drawing.Size(480, 17)
        Me.lblAksiTitle.TabIndex = 5
        Me.lblAksiTitle.Text = "Aksi (alat: cooldown; perlengkapan: habis pakai & menambah segel):"
        '
        'flAksi
        '
        Me.flAksi.AutoScroll = True
        Me.flAksi.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.flAksi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.flAksi.Location = New System.Drawing.Point(20, 198)
        Me.flAksi.Name = "flAksi"
        Me.flAksi.Padding = New System.Windows.Forms.Padding(8)
        Me.flAksi.Size = New System.Drawing.Size(880, 150)
        Me.flAksi.TabIndex = 6
        '
        'lblLogTitle
        '
        Me.lblLogTitle.AutoSize = True
        Me.lblLogTitle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblLogTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
        Me.lblLogTitle.Location = New System.Drawing.Point(20, 360)
        Me.lblLogTitle.Name = "lblLogTitle"
        Me.lblLogTitle.Size = New System.Drawing.Size(120, 17)
        Me.lblLogTitle.TabIndex = 7
        Me.lblLogTitle.Text = "Log Percobaan:"
        '
        'lstLog
        '
        Me.lstLog.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.lstLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lstLog.Font = New System.Drawing.Font("Consolas", 9.5!)
        Me.lstLog.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.lstLog.FormattingEnabled = True
        Me.lstLog.ItemHeight = 15
        Me.lstLog.Location = New System.Drawing.Point(20, 382)
        Me.lstLog.Name = "lstLog"
        Me.lstLog.Size = New System.Drawing.Size(880, 195)
        Me.lstLog.TabIndex = 8
        '
        'pnlBottom
        '
        Me.pnlBottom.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlBottom.Controls.Add(Me.btnMulai)
        Me.pnlBottom.Controls.Add(Me.btnFinal)
        Me.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBottom.Location = New System.Drawing.Point(0, 656)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.Padding = New System.Windows.Forms.Padding(16, 10, 16, 10)
        Me.pnlBottom.Size = New System.Drawing.Size(924, 64)
        Me.pnlBottom.TabIndex = 2
        '
        'btnMulai
        '
        Me.btnMulai.ColorBackground = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.btnMulai.ColorBackground_1 = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.btnMulai.ColorBackground_2 = System.Drawing.Color.FromArgb(109, 40, 217)
        Me.btnMulai.ColorBackground_Pen = System.Drawing.Color.FromArgb(139, 92, 246)
        Me.btnMulai.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnMulai.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnMulai.Margin = New System.Windows.Forms.Padding(4)
        Me.btnMulai.Name = "btnMulai"
        Me.btnMulai.Rounding = True
        Me.btnMulai.RoundingInt = 6
        Me.btnMulai.Size = New System.Drawing.Size(230, 40)
        Me.btnMulai.TabIndex = 0
        Me.btnMulai.TextButton = "MULAI / ULANGI SIMULASI"
        '
        'btnFinal
        '
        Me.btnFinal.ColorBackground = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnFinal.ColorBackground_1 = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnFinal.ColorBackground_2 = System.Drawing.Color.FromArgb(13, 148, 136)
        Me.btnFinal.ColorBackground_Pen = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.btnFinal.Enabled = False
        Me.btnFinal.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnFinal.ForeColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.btnFinal.Margin = New System.Windows.Forms.Padding(12, 4, 4, 4)
        Me.btnFinal.Name = "btnFinal"
        Me.btnFinal.Rounding = True
        Me.btnFinal.RoundingInt = 6
        Me.btnFinal.Size = New System.Drawing.Size(340, 40)
        Me.btnFinal.TabIndex = 1
        Me.btnFinal.TextButton = "JADIKAN PERCOBAAN FINAL & LAPOR HASIL"
        '
        'tm
        '
        Me.tm.Interval = 1000
        '
        'SimulasiForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.ClientSize = New System.Drawing.Size(924, 720)
        Me.Controls.Add(Me.pnlMain)
        Me.Controls.Add(Me.pnlBottom)
        Me.Controls.Add(Me.pnlTop)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "SimulasiForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Simulasi Misi"
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.pnlMain.ResumeLayout(False)
        Me.pnlMain.PerformLayout()
        Me.pnlBottom.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents pnlTopAccent As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblWaktu As System.Windows.Forms.Label
    Friend WithEvents pnlMain As System.Windows.Forms.Panel
    Friend WithEvents lblResTitle As System.Windows.Forms.Label
    Friend WithEvents pbRes As ReaLTaiizor.Controls.CyberProgressBar
    Friend WithEvents lblSegelTitle As System.Windows.Forms.Label
    Friend WithEvents pbSegel As ReaLTaiizor.Controls.CyberProgressBar
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents lblAksiTitle As System.Windows.Forms.Label
    Friend WithEvents flAksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents lblLogTitle As System.Windows.Forms.Label
    Friend WithEvents lstLog As System.Windows.Forms.ListBox
    Friend WithEvents pnlBottom As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnMulai As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents btnFinal As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents tm As System.Windows.Forms.Timer
End Class
