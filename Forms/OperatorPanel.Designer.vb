<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class OperatorPanel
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
        tabSelector = New MaterialSkin.Controls.MaterialTabSelector()
        tabControl = New MaterialSkin.Controls.MaterialTabControl()
        tabLaporan = New TabPage()
        tblLaporan = New TableLayoutPanel()
        pnlLeftWrap = New TableLayoutPanel()
        pnlFormKiri = New FlowLayoutPanel()
        tblInputs = New TableLayoutPanel()
        tKlien = New MaterialSkin.Controls.MaterialTextBox2()
        tKontak = New MaterialSkin.Controls.MaterialTextBox2()
        tProp = New MaterialSkin.Controls.MaterialTextBox2()
        tAlamat = New MaterialSkin.Controls.MaterialTextBox2()
        cProp = New MaterialSkin.Controls.MaterialComboBox()
        cEnt = New MaterialSkin.Controls.MaterialComboBox()
        lblPanik = New Label()
        tbPanik = New TrackBar()
        lblGejala = New Label()
        flGejala = New FlowLayoutPanel()
        tDesk = New MaterialSkin.Controls.MaterialTextBox2()
        btnSimpanLaporan = New MaterialSkin.Controls.MaterialButton()
        pnlPreview = New GamePanel()
        preview = New Label()
        lblPreviewJudul = New Label()
        tabMisi = New TabPage()
        missionBoard = New MissionBoardPanel()
        tabControl.SuspendLayout()
        tabLaporan.SuspendLayout()
        tblLaporan.SuspendLayout()
        pnlLeftWrap.SuspendLayout()
        pnlFormKiri.SuspendLayout()
        tblInputs.SuspendLayout()
        CType(tbPanik, ComponentModel.ISupportInitialize).BeginInit()
        pnlPreview.SuspendLayout()
        tabMisi.SuspendLayout()
        SuspendLayout()
        ' 
        ' tabSelector
        ' 
        tabSelector.BaseTabControl = tabControl
        tabSelector.CharacterCasing = MaterialSkin.Controls.MaterialTabSelector.CustomCharacterCasing.Normal
        tabSelector.Depth = 0
        tabSelector.Dock = DockStyle.Top
        tabSelector.Font = New Font("Roboto", 14.0F, FontStyle.Regular, GraphicsUnit.Pixel)
        tabSelector.Location = New Point(0, 0)
        tabSelector.Margin = New Padding(4, 5, 4, 5)
        tabSelector.MouseState = MaterialSkin.MouseState.HOVER
        tabSelector.Name = "tabSelector"
        tabSelector.Size = New Size(2497, 80)
        tabSelector.TabIndex = 0
        tabSelector.Text = "MaterialTabSelector1"
        ' 
        ' tabControl
        ' 
        tabControl.Controls.Add(tabLaporan)
        tabControl.Controls.Add(tabMisi)
        tabControl.Depth = 0
        tabControl.Dock = DockStyle.Fill
        tabControl.Location = New Point(0, 80)
        tabControl.Margin = New Padding(4, 5, 4, 5)
        tabControl.MouseState = MaterialSkin.MouseState.HOVER
        tabControl.Multiline = True
        tabControl.Name = "tabControl"
        tabControl.SelectedIndex = 0
        tabControl.Size = New Size(2497, 343)
        tabControl.TabIndex = 1
        ' 
        ' tabLaporan
        ' 
        tabLaporan.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        tabLaporan.Controls.Add(tblLaporan)
        tabLaporan.Location = New Point(4, 34)
        tabLaporan.Margin = New Padding(4, 5, 4, 5)
        tabLaporan.Name = "tabLaporan"
        tabLaporan.Padding = New Padding(17, 20, 17, 20)
        tabLaporan.Size = New Size(2489, 305)
        tabLaporan.TabIndex = 0
        tabLaporan.Text = "Laporan Baru"
        ' 
        ' tblLaporan
        ' 
        tblLaporan.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        tblLaporan.ColumnCount = 2
        tblLaporan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55.0F))
        tblLaporan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45.0F))
        tblLaporan.Controls.Add(pnlLeftWrap, 0, 0)
        tblLaporan.Controls.Add(pnlPreview, 1, 0)
        tblLaporan.Dock = DockStyle.Fill
        tblLaporan.Location = New Point(17, 20)
        tblLaporan.Margin = New Padding(4, 5, 4, 5)
        tblLaporan.Name = "tblLaporan"
        tblLaporan.RowCount = 1
        tblLaporan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tblLaporan.Size = New Size(2455, 265)
        tblLaporan.TabIndex = 0
        ' 
        ' pnlLeftWrap
        ' 
        pnlLeftWrap.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        pnlLeftWrap.ColumnCount = 1
        pnlLeftWrap.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        pnlLeftWrap.Controls.Add(pnlFormKiri, 0, 0)
        pnlLeftWrap.Dock = DockStyle.Fill
        pnlLeftWrap.Location = New Point(0, 0)
        pnlLeftWrap.Margin = New Padding(0)
        pnlLeftWrap.Name = "pnlLeftWrap"
        pnlLeftWrap.RowCount = 1
        pnlLeftWrap.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        pnlLeftWrap.Size = New Size(1350, 265)
        pnlLeftWrap.TabIndex = 0
        ' 
        ' pnlFormKiri
        ' 
        pnlFormKiri.Anchor = AnchorStyles.None
        pnlFormKiri.AutoSize = True
        pnlFormKiri.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        pnlFormKiri.Controls.Add(tblInputs)
        pnlFormKiri.Controls.Add(lblPanik)
        pnlFormKiri.Controls.Add(tbPanik)
        pnlFormKiri.Controls.Add(lblGejala)
        pnlFormKiri.Controls.Add(flGejala)
        pnlFormKiri.Controls.Add(tDesk)
        pnlFormKiri.Controls.Add(btnSimpanLaporan)
        pnlFormKiri.FlowDirection = FlowDirection.TopDown
        pnlFormKiri.Location = New Point(214, 5)
        pnlFormKiri.Margin = New Padding(4, 5, 4, 5)
        pnlFormKiri.Name = "pnlFormKiri"
        pnlFormKiri.Padding = New Padding(6, 7, 6, 7)
        pnlFormKiri.Size = New Size(921, 255)
        pnlFormKiri.TabIndex = 0
        pnlFormKiri.WrapContents = False
        ' 
        ' tblInputs
        ' 
        tblInputs.ColumnCount = 2
        tblInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tblInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tblInputs.Controls.Add(tKlien, 0, 0)
        tblInputs.Controls.Add(tKontak, 1, 0)
        tblInputs.Controls.Add(tProp, 0, 1)
        tblInputs.Controls.Add(tAlamat, 1, 1)
        tblInputs.Controls.Add(cProp, 0, 2)
        tblInputs.Controls.Add(cEnt, 1, 2)
        tblInputs.Location = New Point(6, 7)
        tblInputs.Margin = New Padding(0, 0, 0, 7)
        tblInputs.Name = "tblInputs"
        tblInputs.RowCount = 3
        tblInputs.RowStyles.Add(New RowStyle(SizeType.Absolute, 90.0F))
        tblInputs.RowStyles.Add(New RowStyle(SizeType.Absolute, 90.0F))
        tblInputs.RowStyles.Add(New RowStyle(SizeType.Absolute, 90.0F))
        tblInputs.Size = New Size(909, 270)
        tblInputs.TabIndex = 0
        ' 
        ' tKlien
        ' 
        tKlien.AnimateReadOnly = False
        tKlien.BackgroundImageLayout = ImageLayout.None
        tKlien.CharacterCasing = CharacterCasing.Normal
        tKlien.Depth = 0
        tKlien.Dock = DockStyle.Fill
        tKlien.Font = New Font("Microsoft Sans Serif", 16.0F, FontStyle.Regular, GraphicsUnit.Pixel)
        tKlien.HideSelection = True
        tKlien.Hint = "Nama klien"
        tKlien.LeadingIcon = Nothing
        tKlien.Location = New Point(4, 5)
        tKlien.Margin = New Padding(4, 5, 4, 5)
        tKlien.MaxLength = 32767
        tKlien.MouseState = MaterialSkin.MouseState.OUT
        tKlien.Name = "tKlien"
        tKlien.PasswordChar = ChrW(0)
        tKlien.PrefixSuffixText = Nothing
        tKlien.ReadOnly = False
        tKlien.RightToLeft = RightToLeft.No
        tKlien.SelectedText = ""
        tKlien.SelectionLength = 0
        tKlien.SelectionStart = 0
        tKlien.ShortcutsEnabled = True
        tKlien.Size = New Size(446, 48)
        tKlien.TabIndex = 0
        tKlien.TabStop = False
        tKlien.TextAlign = HorizontalAlignment.Left
        tKlien.TrailingIcon = Nothing
        tKlien.UseSystemPasswordChar = False
        ' 
        ' tKontak
        ' 
        tKontak.AnimateReadOnly = False
        tKontak.BackgroundImageLayout = ImageLayout.None
        tKontak.CharacterCasing = CharacterCasing.Normal
        tKontak.Depth = 0
        tKontak.Dock = DockStyle.Fill
        tKontak.Font = New Font("Microsoft Sans Serif", 16.0F, FontStyle.Regular, GraphicsUnit.Pixel)
        tKontak.HideSelection = True
        tKontak.Hint = "Kontak klien"
        tKontak.LeadingIcon = Nothing
        tKontak.Location = New Point(458, 5)
        tKontak.Margin = New Padding(4, 5, 4, 5)
        tKontak.MaxLength = 32767
        tKontak.MouseState = MaterialSkin.MouseState.OUT
        tKontak.Name = "tKontak"
        tKontak.PasswordChar = ChrW(0)
        tKontak.PrefixSuffixText = Nothing
        tKontak.ReadOnly = False
        tKontak.RightToLeft = RightToLeft.No
        tKontak.SelectedText = ""
        tKontak.SelectionLength = 0
        tKontak.SelectionStart = 0
        tKontak.ShortcutsEnabled = True
        tKontak.Size = New Size(447, 48)
        tKontak.TabIndex = 1
        tKontak.TabStop = False
        tKontak.TextAlign = HorizontalAlignment.Left
        tKontak.TrailingIcon = Nothing
        tKontak.UseSystemPasswordChar = False
        ' 
        ' tProp
        ' 
        tProp.AnimateReadOnly = False
        tProp.BackgroundImageLayout = ImageLayout.None
        tProp.CharacterCasing = CharacterCasing.Normal
        tProp.Depth = 0
        tProp.Dock = DockStyle.Fill
        tProp.Font = New Font("Microsoft Sans Serif", 16.0F, FontStyle.Regular, GraphicsUnit.Pixel)
        tProp.HideSelection = True
        tProp.Hint = "Nama properti"
        tProp.LeadingIcon = Nothing
        tProp.Location = New Point(4, 95)
        tProp.Margin = New Padding(4, 5, 4, 5)
        tProp.MaxLength = 32767
        tProp.MouseState = MaterialSkin.MouseState.OUT
        tProp.Name = "tProp"
        tProp.PasswordChar = ChrW(0)
        tProp.PrefixSuffixText = Nothing
        tProp.ReadOnly = False
        tProp.RightToLeft = RightToLeft.No
        tProp.SelectedText = ""
        tProp.SelectionLength = 0
        tProp.SelectionStart = 0
        tProp.ShortcutsEnabled = True
        tProp.Size = New Size(446, 48)
        tProp.TabIndex = 2
        tProp.TabStop = False
        tProp.TextAlign = HorizontalAlignment.Left
        tProp.TrailingIcon = Nothing
        tProp.UseSystemPasswordChar = False
        ' 
        ' tAlamat
        ' 
        tAlamat.AnimateReadOnly = False
        tAlamat.BackgroundImageLayout = ImageLayout.None
        tAlamat.CharacterCasing = CharacterCasing.Normal
        tAlamat.Depth = 0
        tAlamat.Dock = DockStyle.Fill
        tAlamat.Font = New Font("Microsoft Sans Serif", 16.0F, FontStyle.Regular, GraphicsUnit.Pixel)
        tAlamat.HideSelection = True
        tAlamat.Hint = "Alamat properti"
        tAlamat.LeadingIcon = Nothing
        tAlamat.Location = New Point(458, 95)
        tAlamat.Margin = New Padding(4, 5, 4, 5)
        tAlamat.MaxLength = 32767
        tAlamat.MouseState = MaterialSkin.MouseState.OUT
        tAlamat.Name = "tAlamat"
        tAlamat.PasswordChar = ChrW(0)
        tAlamat.PrefixSuffixText = Nothing
        tAlamat.ReadOnly = False
        tAlamat.RightToLeft = RightToLeft.No
        tAlamat.SelectedText = ""
        tAlamat.SelectionLength = 0
        tAlamat.SelectionStart = 0
        tAlamat.ShortcutsEnabled = True
        tAlamat.Size = New Size(447, 48)
        tAlamat.TabIndex = 3
        tAlamat.TabStop = False
        tAlamat.TextAlign = HorizontalAlignment.Left
        tAlamat.TrailingIcon = Nothing
        tAlamat.UseSystemPasswordChar = False
        ' 
        ' cProp
        ' 
        cProp.AutoResize = False
        cProp.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        cProp.Depth = 0
        cProp.Dock = DockStyle.Fill
        cProp.DrawMode = DrawMode.OwnerDrawVariable
        cProp.DropDownHeight = 174
        cProp.DropDownStyle = ComboBoxStyle.DropDownList
        cProp.DropDownWidth = 312
        cProp.Font = New Font("Microsoft Sans Serif", 14.0F, FontStyle.Bold, GraphicsUnit.Pixel)
        cProp.ForeColor = Color.FromArgb(CByte(222), CByte(0), CByte(0), CByte(0))
        cProp.FormattingEnabled = True
        cProp.Hint = "Luas & jenis properti"
        cProp.IntegralHeight = False
        cProp.ItemHeight = 43
        cProp.Location = New Point(4, 185)
        cProp.Margin = New Padding(4, 5, 4, 5)
        cProp.MaxDropDownItems = 4
        cProp.MouseState = MaterialSkin.MouseState.OUT
        cProp.Name = "cProp"
        cProp.Size = New Size(446, 49)
        cProp.StartIndex = 0
        cProp.TabIndex = 4
        ' 
        ' cEnt
        ' 
        cEnt.AutoResize = False
        cEnt.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        cEnt.Depth = 0
        cEnt.Dock = DockStyle.Fill
        cEnt.DrawMode = DrawMode.OwnerDrawVariable
        cEnt.DropDownHeight = 174
        cEnt.DropDownStyle = ComboBoxStyle.DropDownList
        cEnt.DropDownWidth = 312
        cEnt.Font = New Font("Microsoft Sans Serif", 14.0F, FontStyle.Bold, GraphicsUnit.Pixel)
        cEnt.ForeColor = Color.FromArgb(CByte(222), CByte(0), CByte(0), CByte(0))
        cEnt.FormattingEnabled = True
        cEnt.Hint = "Dugaan jenis entitas (katalog)"
        cEnt.IntegralHeight = False
        cEnt.ItemHeight = 43
        cEnt.Location = New Point(458, 185)
        cEnt.Margin = New Padding(4, 5, 4, 5)
        cEnt.MaxDropDownItems = 4
        cEnt.MouseState = MaterialSkin.MouseState.OUT
        cEnt.Name = "cEnt"
        cEnt.Size = New Size(447, 49)
        cEnt.StartIndex = 0
        cEnt.TabIndex = 5
        ' 
        ' lblPanik
        ' 
        lblPanik.AutoSize = True
        lblPanik.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblPanik.ForeColor = Color.FromArgb(CByte(236), CByte(239), CByte(241))
        lblPanik.Location = New Point(10, 291)
        lblPanik.Margin = New Padding(4, 7, 4, 0)
        lblPanik.Name = "lblPanik"
        lblPanik.Size = New Size(315, 25)
        lblPanik.TabIndex = 1
        lblPanik.Text = "Kepanikan klien: 5 / 10 (+10 poin)"
        ' 
        ' tbPanik
        ' 
        tbPanik.AutoSize = False
        tbPanik.Location = New Point(10, 319)
        tbPanik.Margin = New Padding(4, 3, 4, 3)
        tbPanik.Minimum = 1
        tbPanik.Name = "tbPanik"
        tbPanik.Size = New Size(900, 57)
        tbPanik.TabIndex = 2
        tbPanik.Value = 5
        ' 
        ' lblGejala
        ' 
        lblGejala.AutoSize = True
        lblGejala.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblGejala.ForeColor = Color.FromArgb(CByte(0), CByte(229), CByte(197))
        lblGejala.Location = New Point(10, 382)
        lblGejala.Margin = New Padding(4, 3, 4, 3)
        lblGejala.Name = "lblGejala"
        lblGejala.Size = New Size(284, 25)
        lblGejala.TabIndex = 3
        lblGejala.Text = "Gejala gangguan (akumulatif):"
        ' 
        ' flGejala
        ' 
        flGejala.Location = New Point(6, 413)
        flGejala.Margin = New Padding(0, 3, 0, 7)
        flGejala.Name = "flGejala"
        flGejala.Size = New Size(909, 560)
        flGejala.TabIndex = 4
        ' 
        ' tDesk
        ' 
        tDesk.AnimateReadOnly = False
        tDesk.BackgroundImageLayout = ImageLayout.None
        tDesk.CharacterCasing = CharacterCasing.Normal
        tDesk.Depth = 0
        tDesk.Font = New Font("Microsoft Sans Serif", 16.0F, FontStyle.Regular, GraphicsUnit.Pixel)
        tDesk.HideSelection = True
        tDesk.Hint = "Deskripsi kejadian"
        tDesk.LeadingIcon = Nothing
        tDesk.Location = New Point(10, 983)
        tDesk.Margin = New Padding(4, 3, 4, 7)
        tDesk.MaxLength = 32767
        tDesk.MouseState = MaterialSkin.MouseState.OUT
        tDesk.Name = "tDesk"
        tDesk.PasswordChar = ChrW(0)
        tDesk.PrefixSuffixText = Nothing
        tDesk.ReadOnly = False
        tDesk.RightToLeft = RightToLeft.No
        tDesk.SelectedText = ""
        tDesk.SelectionLength = 0
        tDesk.SelectionStart = 0
        tDesk.ShortcutsEnabled = True
        tDesk.Size = New Size(900, 48)
        tDesk.TabIndex = 5
        tDesk.TabStop = False
        tDesk.TextAlign = HorizontalAlignment.Left
        tDesk.TrailingIcon = Nothing
        tDesk.UseSystemPasswordChar = False
        ' 
        ' btnSimpanLaporan
        ' 
        btnSimpanLaporan.AutoSizeMode = AutoSizeMode.GrowAndShrink
        btnSimpanLaporan.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default
        btnSimpanLaporan.Depth = 0
        btnSimpanLaporan.HighEmphasis = True
        btnSimpanLaporan.Icon = Nothing
        btnSimpanLaporan.Location = New Point(10, 1041)
        btnSimpanLaporan.Margin = New Padding(4, 3, 4, 3)
        btnSimpanLaporan.MouseState = MaterialSkin.MouseState.HOVER
        btnSimpanLaporan.Name = "btnSimpanLaporan"
        btnSimpanLaporan.NoAccentTextColor = Color.Empty
        btnSimpanLaporan.Size = New Size(225, 36)
        btnSimpanLaporan.TabIndex = 6
        btnSimpanLaporan.Text = "SIMPAN LAPORAN (WHISPER)"
        btnSimpanLaporan.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        btnSimpanLaporan.UseAccentColor = True
        btnSimpanLaporan.UseVisualStyleBackColor = True
        ' 
        ' pnlPreview
        ' 
        pnlPreview.BackColor = Color.FromArgb(CByte(24), CByte(33), CByte(39))
        pnlPreview.Controls.Add(preview)
        pnlPreview.Controls.Add(lblPreviewJudul)
        pnlPreview.Dock = DockStyle.Fill
        pnlPreview.Location = New Point(1361, 7)
        pnlPreview.Margin = New Padding(11, 7, 6, 7)
        pnlPreview.Name = "pnlPreview"
        pnlPreview.Padding = New Padding(29, 33, 29, 33)
        pnlPreview.Radius = 12
        pnlPreview.Size = New Size(1088, 251)
        pnlPreview.TabIndex = 1
        pnlPreview.TebalBorder = 1.0F
        pnlPreview.WarnaBorder = Color.FromArgb(CByte(55), CByte(71), CByte(79))
        ' 
        ' preview
        ' 
        preview.BackColor = Color.Transparent
        preview.Dock = DockStyle.Fill
        preview.Font = New Font("Consolas", 11.0F)
        preview.ForeColor = Color.FromArgb(CByte(236), CByte(239), CByte(241))
        preview.Location = New Point(29, 90)
        preview.Margin = New Padding(4, 0, 4, 0)
        preview.Name = "preview"
        preview.Padding = New Padding(3, 17, 3, 3)
        preview.Size = New Size(1030, 128)
        preview.TabIndex = 1
        preview.Text = "Memuat pratinjau analisis..."
        ' 
        ' lblPreviewJudul
        ' 
        lblPreviewJudul.BackColor = Color.Transparent
        lblPreviewJudul.Dock = DockStyle.Top
        lblPreviewJudul.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        lblPreviewJudul.ForeColor = Color.FromArgb(CByte(0), CByte(229), CByte(197))
        lblPreviewJudul.Location = New Point(29, 33)
        lblPreviewJudul.Margin = New Padding(4, 0, 4, 0)
        lblPreviewJudul.Name = "lblPreviewJudul"
        lblPreviewJudul.Size = New Size(1030, 57)
        lblPreviewJudul.TabIndex = 0
        lblPreviewJudul.Text = "ANALISIS ANCAMAN — ESTIMASI BIAYA"
        ' 
        ' tabMisi
        ' 
        tabMisi.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        tabMisi.Controls.Add(missionBoard)
        tabMisi.Location = New Point(4, 64)
        tabMisi.Margin = New Padding(4, 5, 4, 5)
        tabMisi.Name = "tabMisi"
        tabMisi.Size = New Size(192, 32)
        tabMisi.TabIndex = 1
        tabMisi.Text = "Daftar Misi / Dashboard"
        ' 
        ' missionBoard
        ' 
        missionBoard.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        missionBoard.Dock = DockStyle.Fill
        missionBoard.Location = New Point(0, 0)
        missionBoard.Margin = New Padding(6, 8, 6, 8)
        missionBoard.Name = "missionBoard"
        missionBoard.Size = New Size(192, 32)
        missionBoard.TabIndex = 0
        ' 
        ' OperatorPanel
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        Controls.Add(tabControl)
        Controls.Add(tabSelector)
        Margin = New Padding(4, 5, 4, 5)
        Name = "OperatorPanel"
        Size = New Size(2497, 423)
        tabControl.ResumeLayout(False)
        tabLaporan.ResumeLayout(False)
        tblLaporan.ResumeLayout(False)
        pnlLeftWrap.ResumeLayout(False)
        pnlLeftWrap.PerformLayout()
        pnlFormKiri.ResumeLayout(False)
        pnlFormKiri.PerformLayout()
        tblInputs.ResumeLayout(False)
        CType(tbPanik, ComponentModel.ISupportInitialize).EndInit()
        pnlPreview.ResumeLayout(False)
        tabMisi.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents tabSelector As MaterialSkin.Controls.MaterialTabSelector
    Friend WithEvents tabControl As MaterialSkin.Controls.MaterialTabControl
    Friend WithEvents tabLaporan As System.Windows.Forms.TabPage
    Friend WithEvents tblLaporan As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlLeftWrap As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlFormKiri As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents tblInputs As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents tKlien As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents tKontak As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents tProp As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents tAlamat As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents cProp As MaterialSkin.Controls.MaterialComboBox
    Friend WithEvents cEnt As MaterialSkin.Controls.MaterialComboBox
    Friend WithEvents lblPanik As System.Windows.Forms.Label
    Friend WithEvents tbPanik As System.Windows.Forms.TrackBar
    Friend WithEvents lblGejala As System.Windows.Forms.Label
    Friend WithEvents flGejala As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents tDesk As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents btnSimpanLaporan As MaterialSkin.Controls.MaterialButton
    Friend WithEvents pnlPreview As BIKA.GamePanel
    Friend WithEvents lblPreviewJudul As System.Windows.Forms.Label
    Friend WithEvents preview As System.Windows.Forms.Label
    Friend WithEvents tabMisi As System.Windows.Forms.TabPage
    Friend WithEvents missionBoard As BIKA.MissionBoardPanel
End Class
