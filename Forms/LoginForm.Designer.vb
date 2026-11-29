<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm
    Inherits MaterialSkin.Controls.MaterialForm

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        canvas = New Panel()
        card = New GamePanel()
        tblLayout = New TableLayoutPanel()
        picLogo = New PictureBox()
        heading = New Label()
        caption = New Label()
        lblWelcome = New Label()
        tEmail = New MaterialSkin.Controls.MaterialTextBox2()
        tPass = New MaterialSkin.Controls.MaterialTextBox2()
        btnLogin = New MaterialSkin.Controls.MaterialButton()
        lblFooter = New Label()
        canvas.SuspendLayout()
        card.SuspendLayout()
        tblLayout.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' canvas
        ' 
        canvas.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        canvas.BackgroundImageLayout = ImageLayout.Stretch
        canvas.Controls.Add(card)
        canvas.Dock = DockStyle.Fill
        canvas.Location = New Point(4, 107)
        canvas.Margin = New Padding(4, 5, 4, 5)
        canvas.Name = "canvas"
        canvas.Size = New Size(1392, 988)
        canvas.TabIndex = 0
        ' 
        ' card
        ' 
        card.Anchor = AnchorStyles.None
        card.BackColor = Color.FromArgb(CByte(24), CByte(33), CByte(39))
        card.Controls.Add(tblLayout)
        card.Location = New Point(361, 43)
        card.Margin = New Padding(4, 5, 4, 5)
        card.Name = "card"
        card.Padding = New Padding(40, 33, 40, 33)
        card.Radius = 14
        card.Size = New Size(671, 900)
        card.TabIndex = 0
        card.TebalBorder = 1.5F
        card.WarnaBorder = Color.FromArgb(CByte(0), CByte(229), CByte(197))
        ' 
        ' tblLayout
        ' 
        tblLayout.BackColor = Color.Transparent
        tblLayout.ColumnCount = 1
        tblLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        tblLayout.Controls.Add(picLogo, 0, 0)
        tblLayout.Controls.Add(heading, 0, 1)
        tblLayout.Controls.Add(caption, 0, 2)
        tblLayout.Controls.Add(lblWelcome, 0, 3)
        tblLayout.Controls.Add(tEmail, 0, 4)
        tblLayout.Controls.Add(tPass, 0, 5)
        tblLayout.Controls.Add(btnLogin, 0, 6)
        tblLayout.Controls.Add(lblFooter, 0, 7)
        tblLayout.Dock = DockStyle.Fill
        tblLayout.Location = New Point(40, 33)
        tblLayout.Margin = New Padding(4, 5, 4, 5)
        tblLayout.Name = "tblLayout"
        tblLayout.RowCount = 8
        tblLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 197F))
        tblLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 70F))
        tblLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 43F))
        tblLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 53F))
        tblLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 107F))
        tblLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 107F))
        tblLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 100F))
        tblLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tblLayout.Size = New Size(591, 834)
        tblLayout.TabIndex = 0
        ' 
        ' picLogo
        ' 
        picLogo.Anchor = AnchorStyles.None
        picLogo.BackColor = Color.Transparent
        picLogo.Location = New Point(217, 7)
        picLogo.Margin = New Padding(4, 5, 4, 5)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(157, 183)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 0
        picLogo.TabStop = False
        ' 
        ' heading
        ' 
        heading.Anchor = AnchorStyles.None
        heading.AutoSize = True
        heading.BackColor = Color.Transparent
        heading.Font = New Font("Segoe UI", 24F, FontStyle.Bold)
        heading.ForeColor = Color.FromArgb(CByte(0), CByte(229), CByte(197))
        heading.Location = New Point(195, 199)
        heading.Margin = New Padding(4, 0, 4, 0)
        heading.Name = "heading"
        heading.Size = New Size(200, 65)
        heading.TabIndex = 1
        heading.Text = "SI-BIKA"
        ' 
        ' caption
        ' 
        caption.Anchor = AnchorStyles.None
        caption.AutoSize = True
        caption.BackColor = Color.Transparent
        caption.Font = New Font("Segoe UI", 9.5F)
        caption.ForeColor = Color.FromArgb(CByte(144), CByte(164), CByte(174))
        caption.Location = New Point(143, 276)
        caption.Margin = New Padding(4, 0, 4, 0)
        caption.Name = "caption"
        caption.Size = New Size(305, 25)
        caption.TabIndex = 2
        caption.Text = "Biro Investigasi & Karantina Anomali"
        ' 
        ' lblWelcome
        ' 
        lblWelcome.Anchor = AnchorStyles.None
        lblWelcome.AutoSize = True
        lblWelcome.BackColor = Color.Transparent
        lblWelcome.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblWelcome.ForeColor = Color.FromArgb(CByte(236), CByte(239), CByte(241))
        lblWelcome.Location = New Point(122, 321)
        lblWelcome.Margin = New Padding(4, 0, 4, 0)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(346, 30)
        lblWelcome.TabIndex = 3
        lblWelcome.Text = "Selamat datang kembali, petugas."
        ' 
        ' tEmail
        ' 
        tEmail.AnimateReadOnly = False
        tEmail.BackgroundImageLayout = ImageLayout.None
        tEmail.CharacterCasing = CharacterCasing.Normal
        tEmail.Depth = 0
        tEmail.Dock = DockStyle.Fill
        tEmail.Font = New Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel)
        tEmail.HideSelection = True
        tEmail.Hint = "Email"
        tEmail.LeadingIcon = Nothing
        tEmail.Location = New Point(6, 373)
        tEmail.Margin = New Padding(6, 10, 6, 10)
        tEmail.MaxLength = 32767
        tEmail.MouseState = MaterialSkin.MouseState.OUT
        tEmail.Name = "tEmail"
        tEmail.PasswordChar = ChrW(0)
        tEmail.PrefixSuffixText = Nothing
        tEmail.ReadOnly = False
        tEmail.RightToLeft = RightToLeft.No
        tEmail.SelectedText = ""
        tEmail.SelectionLength = 0
        tEmail.SelectionStart = 0
        tEmail.ShortcutsEnabled = True
        tEmail.Size = New Size(579, 48)
        tEmail.TabIndex = 0
        tEmail.TabStop = False
        tEmail.TextAlign = HorizontalAlignment.Left
        tEmail.TrailingIcon = Nothing
        tEmail.UseSystemPasswordChar = False
        ' 
        ' tPass
        ' 
        tPass.AnimateReadOnly = False
        tPass.BackgroundImageLayout = ImageLayout.None
        tPass.CharacterCasing = CharacterCasing.Normal
        tPass.Depth = 0
        tPass.Dock = DockStyle.Fill
        tPass.Font = New Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel)
        tPass.HideSelection = True
        tPass.Hint = "Password"
        tPass.LeadingIcon = Nothing
        tPass.Location = New Point(6, 480)
        tPass.Margin = New Padding(6, 10, 6, 10)
        tPass.MaxLength = 32767
        tPass.MouseState = MaterialSkin.MouseState.OUT
        tPass.Name = "tPass"
        tPass.PasswordChar = "●"c
        tPass.PrefixSuffixText = Nothing
        tPass.ReadOnly = False
        tPass.RightToLeft = RightToLeft.No
        tPass.SelectedText = ""
        tPass.SelectionLength = 0
        tPass.SelectionStart = 0
        tPass.ShortcutsEnabled = True
        tPass.Size = New Size(579, 48)
        tPass.TabIndex = 1
        tPass.TabStop = False
        tPass.TextAlign = HorizontalAlignment.Left
        tPass.TrailingIcon = Nothing
        tPass.UseSystemPasswordChar = True
        ' 
        ' btnLogin
        ' 
        btnLogin.AutoSize = False
        btnLogin.AutoSizeMode = AutoSizeMode.GrowAndShrink
        btnLogin.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default
        btnLogin.Depth = 0
        btnLogin.Dock = DockStyle.Fill
        btnLogin.HighEmphasis = True
        btnLogin.Icon = Nothing
        btnLogin.Location = New Point(6, 590)
        btnLogin.Margin = New Padding(6, 13, 6, 13)
        btnLogin.MouseState = MaterialSkin.MouseState.HOVER
        btnLogin.Name = "btnLogin"
        btnLogin.NoAccentTextColor = Color.Empty
        btnLogin.Size = New Size(579, 74)
        btnLogin.TabIndex = 2
        btnLogin.Text = "MASUK KE MARKAS"
        btnLogin.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        btnLogin.UseAccentColor = True
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' lblFooter
        ' 
        lblFooter.Anchor = AnchorStyles.None
        lblFooter.AutoSize = True
        lblFooter.BackColor = Color.Transparent
        lblFooter.Font = New Font("Segoe UI", 8.5F)
        lblFooter.ForeColor = Color.FromArgb(CByte(144), CByte(164), CByte(174))
        lblFooter.Location = New Point(115, 744)
        lblFooter.Margin = New Padding(4, 0, 4, 0)
        lblFooter.Name = "lblFooter"
        lblFooter.Size = New Size(360, 23)
        lblFooter.TabIndex = 4
        lblFooter.Text = "Akses terbatas - hanya petugas BIKA terdaftar"
        ' 
        ' LoginForm
        ' 
        AcceptButton = btnLogin
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1400, 1100)
        Controls.Add(canvas)
        Margin = New Padding(4, 5, 4, 5)
        MinimumSize = New Size(1171, 1000)
        Name = "LoginForm"
        Padding = New Padding(4, 107, 4, 5)
        StartPosition = FormStartPosition.CenterScreen
        Text = "SI-BIKA - Biro Investigasi & Karantina Anomali"
        canvas.ResumeLayout(False)
        card.ResumeLayout(False)
        tblLayout.ResumeLayout(False)
        tblLayout.PerformLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents canvas As System.Windows.Forms.Panel
    Friend WithEvents card As BIKA.GamePanel
    Friend WithEvents tblLayout As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents picLogo As System.Windows.Forms.PictureBox
    Friend WithEvents heading As System.Windows.Forms.Label
    Friend WithEvents caption As System.Windows.Forms.Label
    Friend WithEvents lblWelcome As System.Windows.Forms.Label
    Friend WithEvents tEmail As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents tPass As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents btnLogin As MaterialSkin.Controls.MaterialButton
    Friend WithEvents lblFooter As System.Windows.Forms.Label
End Class
