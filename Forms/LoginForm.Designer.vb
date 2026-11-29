<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm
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
        pnlCard = New Panel()
        lblMode = New Label()
        btnLogin = New ReaLTaiizor.Controls.CyberButton()
        chkShowPass = New CheckBox()
        pnlPassBox = New Panel()
        tPass = New TextBox()
        lblPass = New Label()
        pnlEmailBox = New Panel()
        tEmail = New TextBox()
        lblEmail = New Label()
        lblSubtitle = New Label()
        lblBrand = New Label()
        picLogo = New FontAwesome.Sharp.IconPictureBox()
        pnlAccentTop = New Panel()
        pnlCard.SuspendLayout()
        pnlPassBox.SuspendLayout()
        pnlEmailBox.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlCard
        ' 
        pnlCard.Anchor = AnchorStyles.None
        pnlCard.BackColor = Color.FromArgb(CByte(24), CByte(32), CByte(42))
        pnlCard.BorderStyle = BorderStyle.FixedSingle
        pnlCard.Controls.Add(lblMode)
        pnlCard.Controls.Add(btnLogin)
        pnlCard.Controls.Add(chkShowPass)
        pnlCard.Controls.Add(pnlPassBox)
        pnlCard.Controls.Add(lblPass)
        pnlCard.Controls.Add(pnlEmailBox)
        pnlCard.Controls.Add(lblEmail)
        pnlCard.Controls.Add(lblSubtitle)
        pnlCard.Controls.Add(lblBrand)
        pnlCard.Controls.Add(picLogo)
        pnlCard.Controls.Add(pnlAccentTop)
        pnlCard.Location = New Point(251, 87)
        pnlCard.Margin = New Padding(3, 4, 3, 4)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(525, 706)
        pnlCard.TabIndex = 0
        ' 
        ' lblMode
        ' 
        lblMode.Font = New Font("Segoe UI", 8.5F)
        lblMode.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblMode.Location = New Point(46, 584)
        lblMode.Name = "lblMode"
        lblMode.Size = New Size(432, 53)
        lblMode.TabIndex = 10
        lblMode.Text = "Otorisasi Personel Biro"
        lblMode.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnLogin
        ' 
        btnLogin.Alpha = 255
        btnLogin.BackColor = Color.Transparent
        btnLogin.Background = True
        btnLogin.Background_WidthPen = 1F
        btnLogin.BackgroundPen = False
        btnLogin.ColorBackground = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        btnLogin.ColorBackground_1 = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        btnLogin.ColorBackground_2 = Color.FromArgb(CByte(13), CByte(148), CByte(136))
        btnLogin.ColorBackground_Pen = Color.FromArgb(CByte(48), CByte(63), CByte(80))
        btnLogin.ColorLighting = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        btnLogin.ColorPen_1 = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        btnLogin.ColorPen_2 = Color.FromArgb(CByte(13), CByte(148), CByte(136))
        btnLogin.Cursor = Cursors.Hand
        btnLogin.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom
        btnLogin.Effect_1 = False
        btnLogin.Effect_1_ColorBackground = Color.FromArgb(CByte(29), CByte(200), CByte(238))
        btnLogin.Effect_1_Transparency = 25
        btnLogin.Effect_2 = False
        btnLogin.Effect_2_ColorBackground = Color.White
        btnLogin.Effect_2_Transparency = 20
        btnLogin.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        btnLogin.ForeColor = Color.FromArgb(CByte(15), CByte(20), CByte(26))
        btnLogin.Lighting = False
        btnLogin.LinearGradient_Background = False
        btnLogin.LinearGradientPen = False
        btnLogin.Location = New Point(46, 491)
        btnLogin.Margin = New Padding(3, 4, 3, 4)
        btnLogin.Name = "btnLogin"
        btnLogin.PenWidth = 2
        btnLogin.Rounding = True
        btnLogin.RoundingInt = 8
        btnLogin.Size = New Size(432, 61)
        btnLogin.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        btnLogin.TabIndex = 9
        btnLogin.Tag = "Cyber"
        btnLogin.TextButton = "MASUK KE SISTEM"
        btnLogin.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        btnLogin.Timer_Effect_1 = 5
        btnLogin.Timer_RGB = 300
        ' 
        ' chkShowPass
        ' 
        chkShowPass.AutoSize = True
        chkShowPass.BackColor = Color.Transparent
        chkShowPass.Font = New Font("Segoe UI", 9F)
        chkShowPass.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        chkShowPass.Location = New Point(46, 435)
        chkShowPass.Margin = New Padding(3, 4, 3, 4)
        chkShowPass.Name = "chkShowPass"
        chkShowPass.Size = New Size(169, 24)
        chkShowPass.TabIndex = 8
        chkShowPass.Text = "Tampilkan kata sandi"
        chkShowPass.UseVisualStyleBackColor = False
        ' 
        ' pnlPassBox
        ' 
        pnlPassBox.BackColor = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        pnlPassBox.BorderStyle = BorderStyle.FixedSingle
        pnlPassBox.Controls.Add(tPass)
        pnlPassBox.Cursor = Cursors.IBeam
        pnlPassBox.Location = New Point(46, 368)
        pnlPassBox.Margin = New Padding(3, 4, 3, 4)
        pnlPassBox.Name = "pnlPassBox"
        pnlPassBox.Padding = New Padding(11, 9, 11, 9)
        pnlPassBox.Size = New Size(432, 50)
        pnlPassBox.TabIndex = 7
        ' 
        ' tPass
        ' 
        tPass.BackColor = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        tPass.BorderStyle = BorderStyle.None
        tPass.Dock = DockStyle.Fill
        tPass.Font = New Font("Segoe UI", 11F)
        tPass.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        tPass.Location = New Point(11, 9)
        tPass.Margin = New Padding(3, 4, 3, 4)
        tPass.MaxLength = 120
        tPass.Name = "tPass"
        tPass.Size = New Size(408, 25)
        tPass.TabIndex = 0
        tPass.UseSystemPasswordChar = True
        ' 
        ' lblPass
        ' 
        lblPass.AutoSize = True
        lblPass.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblPass.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblPass.Location = New Point(46, 339)
        lblPass.Name = "lblPass"
        lblPass.Size = New Size(99, 20)
        lblPass.TabIndex = 6
        lblPass.Text = "KATA SANDI"
        ' 
        ' pnlEmailBox
        ' 
        pnlEmailBox.BackColor = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        pnlEmailBox.BorderStyle = BorderStyle.FixedSingle
        pnlEmailBox.Controls.Add(tEmail)
        pnlEmailBox.Cursor = Cursors.IBeam
        pnlEmailBox.Location = New Point(46, 269)
        pnlEmailBox.Margin = New Padding(3, 4, 3, 4)
        pnlEmailBox.Name = "pnlEmailBox"
        pnlEmailBox.Padding = New Padding(11, 9, 11, 9)
        pnlEmailBox.Size = New Size(432, 50)
        pnlEmailBox.TabIndex = 5
        ' 
        ' tEmail
        ' 
        tEmail.BackColor = Color.FromArgb(CByte(32), CByte(43), CByte(56))
        tEmail.BorderStyle = BorderStyle.None
        tEmail.Dock = DockStyle.Fill
        tEmail.Font = New Font("Segoe UI", 11F)
        tEmail.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        tEmail.Location = New Point(11, 9)
        tEmail.Margin = New Padding(3, 4, 3, 4)
        tEmail.MaxLength = 120
        tEmail.Name = "tEmail"
        tEmail.Size = New Size(408, 25)
        tEmail.TabIndex = 0
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblEmail.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblEmail.Location = New Point(46, 240)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(133, 20)
        lblEmail.TabIndex = 4
        lblEmail.Text = "EMAIL PERSONEL"
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblSubtitle.ForeColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        lblSubtitle.Location = New Point(27, 184)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(469, 29)
        lblSubtitle.TabIndex = 3
        lblSubtitle.Text = "BIRO INVESTIGASI & KARANTINA ANOMALI"
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblBrand
        ' 
        lblBrand.Font = New Font("Segoe UI", 20F, FontStyle.Bold)
        lblBrand.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        lblBrand.Location = New Point(27, 131)
        lblBrand.Name = "lblBrand"
        lblBrand.Size = New Size(469, 51)
        lblBrand.TabIndex = 2
        lblBrand.Text = "SI-BIKA"
        lblBrand.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' picLogo
        ' 
        picLogo.BackColor = Color.Transparent
        picLogo.ForeColor = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        picLogo.IconChar = FontAwesome.Sharp.IconChar.Ghost
        picLogo.IconColor = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        picLogo.IconFont = FontAwesome.Sharp.IconFont.Auto
        picLogo.IconSize = 73
        picLogo.Location = New Point(225, 37)
        picLogo.Margin = New Padding(3, 4, 3, 4)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(73, 85)
        picLogo.TabIndex = 1
        picLogo.TabStop = False
        ' 
        ' pnlAccentTop
        ' 
        pnlAccentTop.BackColor = Color.FromArgb(CByte(20), CByte(184), CByte(166))
        pnlAccentTop.Dock = DockStyle.Top
        pnlAccentTop.Location = New Point(0, 0)
        pnlAccentTop.Margin = New Padding(3, 4, 3, 4)
        pnlAccentTop.Name = "pnlAccentTop"
        pnlAccentTop.Size = New Size(523, 5)
        pnlAccentTop.TabIndex = 0
        ' 
        ' LoginForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(15), CByte(20), CByte(26))
        ClientSize = New Size(1029, 880)
        Controls.Add(pnlCard)
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(683, 758)
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "SI-BIKA - Biro Investigasi & Karantina Anomali"
        pnlCard.ResumeLayout(False)
        pnlCard.PerformLayout()
        pnlPassBox.ResumeLayout(False)
        pnlPassBox.PerformLayout()
        pnlEmailBox.ResumeLayout(False)
        pnlEmailBox.PerformLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlCard As System.Windows.Forms.Panel
    Friend WithEvents pnlAccentTop As System.Windows.Forms.Panel
    Friend WithEvents picLogo As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblBrand As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents pnlEmailBox As System.Windows.Forms.Panel
    Friend WithEvents tEmail As System.Windows.Forms.TextBox
    Friend WithEvents lblPass As System.Windows.Forms.Label
    Friend WithEvents pnlPassBox As System.Windows.Forms.Panel
    Friend WithEvents tPass As System.Windows.Forms.TextBox
    Friend WithEvents chkShowPass As System.Windows.Forms.CheckBox
    Friend WithEvents btnLogin As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents lblMode As System.Windows.Forms.Label
End Class
