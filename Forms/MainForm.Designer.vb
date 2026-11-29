<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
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
        Me.pnlTopBar = New System.Windows.Forms.Panel()
        Me.pnlTopAccent = New System.Windows.Forms.Panel()
        Me.picBrand = New FontAwesome.Sharp.IconPictureBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlRightControls = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.lblRoleBadge = New System.Windows.Forms.Label()
        Me.btnLogout = New ReaLTaiizor.Controls.CyberButton()
        Me.pnlHost = New System.Windows.Forms.Panel()
        Me.pnlTopBar.SuspendLayout()
        CType(Me.picBrand, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRightControls.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTopBar
        '
        Me.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(24, 32, 42)
        Me.pnlTopBar.Controls.Add(Me.pnlRightControls)
        Me.pnlTopBar.Controls.Add(Me.lblTitle)
        Me.pnlTopBar.Controls.Add(Me.picBrand)
        Me.pnlTopBar.Controls.Add(Me.pnlTopAccent)
        Me.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTopBar.Location = New System.Drawing.Point(0, 0)
        Me.pnlTopBar.Name = "pnlTopBar"
        Me.pnlTopBar.Size = New System.Drawing.Size(1180, 60)
        Me.pnlTopBar.TabIndex = 0
        '
        'pnlTopAccent
        '
        Me.pnlTopAccent.BackColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.pnlTopAccent.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlTopAccent.Location = New System.Drawing.Point(0, 58)
        Me.pnlTopAccent.Name = "pnlTopAccent"
        Me.pnlTopAccent.Size = New System.Drawing.Size(1180, 2)
        Me.pnlTopAccent.TabIndex = 0
        '
        'picBrand
        '
        Me.picBrand.BackColor = System.Drawing.Color.Transparent
        Me.picBrand.IconChar = FontAwesome.Sharp.IconChar.Ghost
        Me.picBrand.IconColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.picBrand.IconFont = FontAwesome.Sharp.IconFont.Auto
        Me.picBrand.IconSize = 26
        Me.picBrand.Location = New System.Drawing.Point(18, 15)
        Me.picBrand.Name = "picBrand"
        Me.picBrand.Size = New System.Drawing.Size(30, 30)
        Me.picBrand.TabIndex = 1
        Me.picBrand.TabStop = False
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.lblTitle.Location = New System.Drawing.Point(56, 17)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(74, 25)
        Me.lblTitle.TabIndex = 2
        Me.lblTitle.Text = "SI-BIKA"
        '
        'pnlRightControls
        '
        Me.pnlRightControls.AutoSize = True
        Me.pnlRightControls.Controls.Add(Me.lblUser)
        Me.pnlRightControls.Controls.Add(Me.lblRoleBadge)
        Me.pnlRightControls.Controls.Add(Me.btnLogout)
        Me.pnlRightControls.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlRightControls.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
        Me.pnlRightControls.Location = New System.Drawing.Point(820, 0)
        Me.pnlRightControls.Name = "pnlRightControls"
        Me.pnlRightControls.Padding = New System.Windows.Forms.Padding(8, 11, 16, 11)
        Me.pnlRightControls.Size = New System.Drawing.Size(360, 58)
        Me.pnlRightControls.TabIndex = 4
        Me.pnlRightControls.WrapContents = False
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblUser.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.lblUser.Margin = New System.Windows.Forms.Padding(6, 7, 10, 0)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(96, 17)
        Me.lblUser.TabIndex = 0
        Me.lblUser.Text = "Nama Personel"
        '
        'lblRoleBadge
        '
        Me.lblRoleBadge.AutoSize = True
        Me.lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(20, 184, 166)
        Me.lblRoleBadge.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblRoleBadge.ForeColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.lblRoleBadge.Margin = New System.Windows.Forms.Padding(0, 5, 14, 0)
        Me.lblRoleBadge.Name = "lblRoleBadge"
        Me.lblRoleBadge.Padding = New System.Windows.Forms.Padding(10, 4, 10, 4)
        Me.lblRoleBadge.Size = New System.Drawing.Size(64, 23)
        Me.lblRoleBadge.TabIndex = 1
        Me.lblRoleBadge.Text = "KEPALA"
        '
        'btnLogout
        '
        Me.btnLogout.Alpha = 255
        Me.btnLogout.Background = True
        Me.btnLogout.Background_WidthPen = 1.0!
        Me.btnLogout.BackgroundPen = True
        Me.btnLogout.ColorBackground = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnLogout.ColorBackground_1 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnLogout.ColorBackground_2 = System.Drawing.Color.FromArgb(32, 43, 56)
        Me.btnLogout.ColorBackground_Pen = System.Drawing.Color.FromArgb(185, 28, 28)
        Me.btnLogout.ColorLighting = System.Drawing.Color.FromArgb(185, 28, 28)
        Me.btnLogout.ColorPen_1 = System.Drawing.Color.FromArgb(185, 28, 28)
        Me.btnLogout.ColorPen_2 = System.Drawing.Color.FromArgb(185, 28, 28)
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.Effect_1 = False
        Me.btnLogout.Effect_2 = False
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogout.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.btnLogout.Lighting = False
        Me.btnLogout.LinearGradient_Background = False
        Me.btnLogout.LinearGradientPen = False
        Me.btnLogout.Margin = New System.Windows.Forms.Padding(0, 1, 0, 0)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.PenWidth = 1
        Me.btnLogout.RGB = False
        Me.btnLogout.Rounding = True
        Me.btnLogout.RoundingInt = 6
        Me.btnLogout.Size = New System.Drawing.Size(96, 34)
        Me.btnLogout.TabIndex = 2
        Me.btnLogout.TextButton = "KELUAR"
        '
        'pnlHost
        '
        Me.pnlHost.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.pnlHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlHost.Location = New System.Drawing.Point(0, 60)
        Me.pnlHost.Name = "pnlHost"
        Me.pnlHost.Size = New System.Drawing.Size(1180, 640)
        Me.pnlHost.TabIndex = 1
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(15, 20, 26)
        Me.ClientSize = New System.Drawing.Size(1180, 700)
        Me.Controls.Add(Me.pnlHost)
        Me.Controls.Add(Me.pnlTopBar)
        Me.MinimumSize = New System.Drawing.Size(1100, 700)
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SI-BIKA - Biro Investigasi & Karantina Anomali"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlTopBar.ResumeLayout(False)
        Me.pnlTopBar.PerformLayout()
        CType(Me.picBrand, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRightControls.ResumeLayout(False)
        Me.pnlRightControls.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTopBar As System.Windows.Forms.Panel
    Friend WithEvents pnlTopAccent As System.Windows.Forms.Panel
    Friend WithEvents picBrand As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlRightControls As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents lblRoleBadge As System.Windows.Forms.Label
    Friend WithEvents btnLogout As ReaLTaiizor.Controls.CyberButton
    Friend WithEvents pnlHost As System.Windows.Forms.Panel
End Class
