<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LogistikPanel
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
        pnlNav = New Panel()
        tabSelector = New MaterialSkin.Controls.MaterialTabSelector()
        tabControl = New MaterialSkin.Controls.MaterialTabControl()
        tabReq = New TabPage()
        papanReq = New FlowLayoutPanel()
        barReq = New GamePanel()
        lblInfoReq = New Label()
        tabStok = New TabPage()
        papanStok = New FlowLayoutPanel()
        barStok = New GamePanel()
        lblInfoStok = New Label()
        tabMutasi = New TabPage()
        gMut = New DataGridView()
        flNavLeft = New FlowLayoutPanel()
        btnRefreshNav = New FontAwesome.Sharp.IconButton()
        btnEksporMut = New Button()
        pnlNav.SuspendLayout()
        tabControl.SuspendLayout()
        tabReq.SuspendLayout()
        barReq.SuspendLayout()
        tabStok.SuspendLayout()
        barStok.SuspendLayout()
        tabMutasi.SuspendLayout()
        CType(gMut, ComponentModel.ISupportInitialize).BeginInit()
        flNavLeft.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlNav
        ' 
        pnlNav.BackColor = Color.FromArgb(CByte(38), CByte(50), CByte(56))
        pnlNav.Controls.Add(tabSelector)
        pnlNav.Controls.Add(flNavLeft)
        pnlNav.Dock = DockStyle.Top
        pnlNav.Location = New Point(0, 0)
        pnlNav.Margin = New Padding(4)
        pnlNav.Name = "pnlNav"
        pnlNav.Size = New Size(2497, 72)
        pnlNav.TabIndex = 0
        ' 
        ' tabSelector
        ' 
        tabSelector.BaseTabControl = tabControl
        tabSelector.CharacterCasing = MaterialSkin.Controls.MaterialTabSelector.CustomCharacterCasing.Normal
        tabSelector.Depth = 0
        tabSelector.Dock = DockStyle.Fill
        tabSelector.Font = New Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel)
        tabSelector.Location = New Point(310, 0)
        tabSelector.Margin = New Padding(0)
        tabSelector.MouseState = MaterialSkin.MouseState.HOVER
        tabSelector.Name = "tabSelector"
        tabSelector.Size = New Size(2187, 72)
        tabSelector.TabIndex = 1
        tabSelector.Text = "MaterialTabSelector1"
        ' 
        ' tabControl
        ' 
        tabControl.Controls.Add(tabReq)
        tabControl.Controls.Add(tabStok)
        tabControl.Controls.Add(tabMutasi)
        tabControl.Depth = 0
        tabControl.Dock = DockStyle.Fill
        tabControl.Location = New Point(0, 72)
        tabControl.Margin = New Padding(6, 8, 6, 8)
        tabControl.MouseState = MaterialSkin.MouseState.HOVER
        tabControl.Multiline = True
        tabControl.Name = "tabControl"
        tabControl.SelectedIndex = 0
        tabControl.Size = New Size(2497, 531)
        tabControl.TabIndex = 1
        ' 
        ' tabReq
        ' 
        tabReq.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        tabReq.Controls.Add(papanReq)
        tabReq.Controls.Add(barReq)
        tabReq.Location = New Point(4, 34)
        tabReq.Margin = New Padding(6, 8, 6, 8)
        tabReq.Name = "tabReq"
        tabReq.Size = New Size(2489, 493)
        tabReq.TabIndex = 0
        tabReq.Text = "Antrean Permintaan"
        ' 
        ' papanReq
        ' 
        papanReq.AutoScroll = True
        papanReq.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        papanReq.Dock = DockStyle.Fill
        papanReq.Location = New Point(0, 57)
        papanReq.Margin = New Padding(6, 8, 6, 8)
        papanReq.Name = "papanReq"
        papanReq.Padding = New Padding(21, 18, 21, 18)
        papanReq.Size = New Size(2489, 436)
        papanReq.TabIndex = 1
        ' 
        ' barReq
        ' 
        barReq.BackColor = Color.FromArgb(CByte(24), CByte(33), CByte(39))
        barReq.Controls.Add(lblInfoReq)
        barReq.Dock = DockStyle.Top
        barReq.Location = New Point(0, 0)
        barReq.Margin = New Padding(6, 8, 6, 8)
        barReq.Name = "barReq"
        barReq.Padding = New Padding(21, 12, 21, 12)
        barReq.Radius = 0
        barReq.Size = New Size(2489, 57)
        barReq.TabIndex = 0
        barReq.TebalBorder = 1F
        barReq.WarnaBorder = Color.FromArgb(CByte(55), CByte(71), CByte(79))
        ' 
        ' lblInfoReq
        ' 
        lblInfoReq.AutoSize = True
        lblInfoReq.BackColor = Color.Transparent
        lblInfoReq.Dock = DockStyle.Left
        lblInfoReq.Font = New Font("Segoe UI", 9.5F)
        lblInfoReq.ForeColor = Color.FromArgb(CByte(255), CByte(193), CByte(7))
        lblInfoReq.Location = New Point(21, 12)
        lblInfoReq.Margin = New Padding(4, 0, 4, 0)
        lblInfoReq.Name = "lblInfoReq"
        lblInfoReq.Size = New Size(0, 25)
        lblInfoReq.TabIndex = 0
        ' 
        ' tabStok
        ' 
        tabStok.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        tabStok.Controls.Add(papanStok)
        tabStok.Controls.Add(barStok)
        tabStok.Location = New Point(4, 34)
        tabStok.Margin = New Padding(6, 8, 6, 8)
        tabStok.Name = "tabStok"
        tabStok.Size = New Size(2489, 493)
        tabStok.TabIndex = 1
        tabStok.Text = "Inventaris Alat & Perlengkapan"
        ' 
        ' papanStok
        ' 
        papanStok.AutoScroll = True
        papanStok.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        papanStok.Dock = DockStyle.Fill
        papanStok.Location = New Point(0, 41)
        papanStok.Margin = New Padding(6, 8, 6, 8)
        papanStok.Name = "papanStok"
        papanStok.Padding = New Padding(21, 18, 21, 18)
        papanStok.Size = New Size(2489, 452)
        papanStok.TabIndex = 1
        ' 
        ' barStok
        ' 
        barStok.BackColor = Color.FromArgb(CByte(24), CByte(33), CByte(39))
        barStok.Controls.Add(lblInfoStok)
        barStok.Dock = DockStyle.Top
        barStok.Location = New Point(0, 0)
        barStok.Margin = New Padding(6, 8, 6, 8)
        barStok.Name = "barStok"
        barStok.Padding = New Padding(21, 12, 21, 12)
        barStok.Radius = 0
        barStok.Size = New Size(2489, 41)
        barStok.TabIndex = 0
        barStok.TebalBorder = 1F
        barStok.WarnaBorder = Color.FromArgb(CByte(55), CByte(71), CByte(79))
        ' 
        ' lblInfoStok
        ' 
        lblInfoStok.AutoSize = True
        lblInfoStok.BackColor = Color.Transparent
        lblInfoStok.Dock = DockStyle.Left
        lblInfoStok.Font = New Font("Segoe UI", 9.5F)
        lblInfoStok.ForeColor = Color.FromArgb(CByte(255), CByte(193), CByte(7))
        lblInfoStok.Location = New Point(21, 12)
        lblInfoStok.Margin = New Padding(4, 0, 4, 0)
        lblInfoStok.Name = "lblInfoStok"
        lblInfoStok.Size = New Size(0, 25)
        lblInfoStok.TabIndex = 0
        ' 
        ' tabMutasi
        ' 
        tabMutasi.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        tabMutasi.Controls.Add(gMut)
        tabMutasi.Location = New Point(4, 34)
        tabMutasi.Margin = New Padding(6, 8, 6, 8)
        tabMutasi.Name = "tabMutasi"
        tabMutasi.Size = New Size(2489, 493)
        tabMutasi.TabIndex = 2
        tabMutasi.Text = "Riwayat Mutasi"
        ' 
        ' gMut
        ' 
        gMut.AllowUserToAddRows = False
        gMut.AllowUserToDeleteRows = False
        gMut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        gMut.BackgroundColor = Color.FromArgb(CByte(24), CByte(33), CByte(39))
        gMut.BorderStyle = BorderStyle.None
        gMut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        gMut.Dock = DockStyle.Fill
        gMut.EnableHeadersVisualStyles = False
        gMut.Location = New Point(0, 0)
        gMut.Margin = New Padding(6, 8, 6, 8)
        gMut.MultiSelect = False
        gMut.Name = "gMut"
        gMut.ReadOnly = True
        gMut.RowHeadersVisible = False
        gMut.RowHeadersWidth = 62
        gMut.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        gMut.Size = New Size(2489, 493)
        gMut.TabIndex = 0
        ' 
        ' flNavLeft
        ' 
        flNavLeft.AutoSize = True
        flNavLeft.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flNavLeft.BackColor = Color.Transparent
        flNavLeft.Controls.Add(btnRefreshNav)
        flNavLeft.Controls.Add(btnEksporMut)
        flNavLeft.Dock = DockStyle.Left
        flNavLeft.Location = New Point(0, 0)
        flNavLeft.Margin = New Padding(0)
        flNavLeft.Name = "flNavLeft"
        flNavLeft.Padding = New Padding(12, 9, 9, 9)
        flNavLeft.Size = New Size(310, 72)
        flNavLeft.TabIndex = 0
        flNavLeft.WrapContents = False
        ' 
        ' btnRefreshNav
        ' 
        btnRefreshNav.BackColor = Color.FromArgb(CByte(0), CByte(77), CByte(64))
        btnRefreshNav.Cursor = Cursors.Hand
        btnRefreshNav.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(229), CByte(197))
        btnRefreshNav.FlatStyle = FlatStyle.Flat
        btnRefreshNav.IconChar = FontAwesome.Sharp.IconChar.Refresh
        btnRefreshNav.IconColor = Color.FromArgb(CByte(0), CByte(229), CByte(197))
        btnRefreshNav.IconFont = FontAwesome.Sharp.IconFont.Auto
        btnRefreshNav.IconSize = 20
        btnRefreshNav.Location = New Point(12, 9)
        btnRefreshNav.Margin = New Padding(0, 0, 9, 0)
        btnRefreshNav.Name = "btnRefreshNav"
        btnRefreshNav.Size = New Size(54, 54)
        btnRefreshNav.TabIndex = 0
        btnRefreshNav.UseVisualStyleBackColor = False
        ' 
        ' btnEksporMut
        ' 
        btnEksporMut.AutoSize = True
        btnEksporMut.BackColor = Color.FromArgb(CByte(34), CByte(46), CByte(53))
        btnEksporMut.Cursor = Cursors.Hand
        btnEksporMut.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(229), CByte(197))
        btnEksporMut.FlatStyle = FlatStyle.Flat
        btnEksporMut.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnEksporMut.ForeColor = Color.FromArgb(CByte(0), CByte(229), CByte(197))
        btnEksporMut.Location = New Point(75, 9)
        btnEksporMut.Margin = New Padding(0)
        btnEksporMut.Name = "btnEksporMut"
        btnEksporMut.Padding = New Padding(15, 0, 15, 0)
        btnEksporMut.Size = New Size(226, 56)
        btnEksporMut.TabIndex = 1
        btnEksporMut.Text = "EKSPOR CSV"
        btnEksporMut.UseVisualStyleBackColor = False
        btnEksporMut.Visible = False
        ' 
        ' LogistikPanel
        ' 
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        Controls.Add(tabControl)
        Controls.Add(pnlNav)
        Margin = New Padding(4)
        Name = "LogistikPanel"
        Size = New Size(2497, 603)
        pnlNav.ResumeLayout(False)
        pnlNav.PerformLayout()
        tabControl.ResumeLayout(False)
        tabReq.ResumeLayout(False)
        barReq.ResumeLayout(False)
        barReq.PerformLayout()
        tabStok.ResumeLayout(False)
        barStok.ResumeLayout(False)
        barStok.PerformLayout()
        tabMutasi.ResumeLayout(False)
        CType(gMut, ComponentModel.ISupportInitialize).EndInit()
        flNavLeft.ResumeLayout(False)
        flNavLeft.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlNav As System.Windows.Forms.Panel
    Friend WithEvents flNavLeft As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnRefreshNav As FontAwesome.Sharp.IconButton
    Friend WithEvents btnEksporMut As System.Windows.Forms.Button
    Friend WithEvents tabSelector As MaterialSkin.Controls.MaterialTabSelector
    Friend WithEvents tabControl As MaterialSkin.Controls.MaterialTabControl
    Friend WithEvents tabReq As System.Windows.Forms.TabPage
    Friend WithEvents barReq As BIKA.GamePanel
    Friend WithEvents lblInfoReq As System.Windows.Forms.Label
    Friend WithEvents papanReq As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents tabStok As System.Windows.Forms.TabPage
    Friend WithEvents barStok As BIKA.GamePanel
    Friend WithEvents lblInfoStok As System.Windows.Forms.Label
    Friend WithEvents papanStok As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents tabMutasi As System.Windows.Forms.TabPage
    Friend WithEvents gMut As System.Windows.Forms.DataGridView
End Class
