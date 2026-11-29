<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ResultDialog
    Inherits MaterialSkin.Controls.MaterialForm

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
        pnlBody = New System.Windows.Forms.Panel()
        tNamaEntitas = New MaterialSkin.Controls.MaterialTextBox2()
        lblSifat = New System.Windows.Forms.Label()
        tblSifat = New System.Windows.Forms.TableLayoutPanel()
        btnJinak = New System.Windows.Forms.Button()
        btnJahat = New System.Windows.Forms.Button()
        lblKalah = New System.Windows.Forms.Label()
        pnlFoot = New System.Windows.Forms.FlowLayoutPanel()
        btnSimpan = New MaterialSkin.Controls.MaterialButton()
        btnBatal = New MaterialSkin.Controls.MaterialButton()
        pnlBody.SuspendLayout()
        tblSifat.SuspendLayout()
        pnlFoot.SuspendLayout()
        SuspendLayout()
        '
        'pnlBody
        '
        pnlBody.BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        pnlBody.Controls.Add(lblKalah)
        pnlBody.Controls.Add(tblSifat)
        pnlBody.Controls.Add(lblSifat)
        pnlBody.Controls.Add(tNamaEntitas)
        pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
        pnlBody.Location = New System.Drawing.Point(3, 64)
        pnlBody.Name = "pnlBody"
        pnlBody.Padding = New System.Windows.Forms.Padding(20, 18, 20, 12)
        pnlBody.Size = New System.Drawing.Size(494, 200)
        pnlBody.TabIndex = 0
        '
        'tNamaEntitas
        '
        tNamaEntitas.AnimateReadOnly = False
        tNamaEntitas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        tNamaEntitas.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal
        tNamaEntitas.Depth = 0
        tNamaEntitas.Dock = System.Windows.Forms.DockStyle.Top
        tNamaEntitas.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        tNamaEntitas.HideSelection = True
        tNamaEntitas.Hint = "Nama entitas"
        tNamaEntitas.LeadingIcon = Nothing
        tNamaEntitas.Location = New System.Drawing.Point(20, 18)
        tNamaEntitas.Margin = New System.Windows.Forms.Padding(4)
        tNamaEntitas.MaxLength = 32767
        tNamaEntitas.MouseState = MaterialSkin.MouseState.OUT
        tNamaEntitas.Name = "tNamaEntitas"
        tNamaEntitas.PasswordChar = ChrW(0)
        tNamaEntitas.PrefixSuffixText = Nothing
        tNamaEntitas.ReadOnly = False
        tNamaEntitas.RightToLeft = System.Windows.Forms.RightToLeft.No
        tNamaEntitas.SelectedText = ""
        tNamaEntitas.SelectionLength = 0
        tNamaEntitas.SelectionStart = 0
        tNamaEntitas.ShortcutsEnabled = True
        tNamaEntitas.Size = New System.Drawing.Size(454, 50)
        tNamaEntitas.TabIndex = 0
        tNamaEntitas.TabStop = True
        tNamaEntitas.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        tNamaEntitas.TrailingIcon = Nothing
        tNamaEntitas.UseSystemPasswordChar = False
        '
        'lblSifat
        '
        lblSifat.BackColor = System.Drawing.Color.Transparent
        lblSifat.Dock = System.Windows.Forms.DockStyle.Top
        lblSifat.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        lblSifat.ForeColor = System.Drawing.Color.FromArgb(144, 164, 174)
        lblSifat.Location = New System.Drawing.Point(20, 68)
        lblSifat.Name = "lblSifat"
        lblSifat.Padding = New System.Windows.Forms.Padding(0, 10, 0, 4)
        lblSifat.Size = New System.Drawing.Size(454, 32)
        lblSifat.TabIndex = 1
        lblSifat.Text = "Sifat Entitas (Koleksi / Karantina):"
        '
        'tblSifat
        '
        tblSifat.BackColor = System.Drawing.Color.Transparent
        tblSifat.ColumnCount = 2
        tblSifat.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0F))
        tblSifat.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0F))
        tblSifat.Controls.Add(btnJinak, 0, 0)
        tblSifat.Controls.Add(btnJahat, 1, 0)
        tblSifat.Dock = System.Windows.Forms.DockStyle.Top
        tblSifat.Location = New System.Drawing.Point(20, 100)
        tblSifat.Name = "tblSifat"
        tblSifat.RowCount = 1
        tblSifat.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0F))
        tblSifat.Size = New System.Drawing.Size(454, 72)
        tblSifat.TabIndex = 2
        '
        'btnJinak
        '
        btnJinak.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        btnJinak.Cursor = System.Windows.Forms.Cursors.Hand
        btnJinak.Dock = System.Windows.Forms.DockStyle.Fill
        btnJinak.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(55, 71, 79)
        btnJinak.FlatAppearance.BorderSize = 2
        btnJinak.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnJinak.Font = New System.Drawing.Font("Segoe UI", 12.0F, System.Drawing.FontStyle.Bold)
        btnJinak.ForeColor = System.Drawing.Color.White
        btnJinak.Location = New System.Drawing.Point(0, 4)
        btnJinak.Margin = New System.Windows.Forms.Padding(0, 4, 8, 4)
        btnJinak.Name = "btnJinak"
        btnJinak.Size = New System.Drawing.Size(219, 64)
        btnJinak.TabIndex = 0
        btnJinak.Text = "JINAK"
        btnJinak.UseVisualStyleBackColor = False
        '
        'btnJahat
        '
        btnJahat.BackColor = System.Drawing.Color.FromArgb(183, 28, 28)
        btnJahat.Cursor = System.Windows.Forms.Cursors.Hand
        btnJahat.Dock = System.Windows.Forms.DockStyle.Fill
        btnJahat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(239, 83, 80)
        btnJahat.FlatAppearance.BorderSize = 2
        btnJahat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnJahat.Font = New System.Drawing.Font("Segoe UI", 12.0F, System.Drawing.FontStyle.Bold)
        btnJahat.ForeColor = System.Drawing.Color.White
        btnJahat.Location = New System.Drawing.Point(235, 4)
        btnJahat.Margin = New System.Windows.Forms.Padding(8, 4, 0, 4)
        btnJahat.Name = "btnJahat"
        btnJahat.Size = New System.Drawing.Size(219, 64)
        btnJahat.TabIndex = 1
        btnJahat.Text = "JAHAT"
        btnJahat.UseVisualStyleBackColor = False
        '
        'lblKalah
        '
        lblKalah.BackColor = System.Drawing.Color.Transparent
        lblKalah.Dock = System.Windows.Forms.DockStyle.Top
        lblKalah.Font = New System.Drawing.Font("Segoe UI", 10.0F, System.Drawing.FontStyle.Bold)
        lblKalah.ForeColor = System.Drawing.Color.FromArgb(239, 83, 80)
        lblKalah.Location = New System.Drawing.Point(20, 172)
        lblKalah.Name = "lblKalah"
        lblKalah.Padding = New System.Windows.Forms.Padding(0, 12, 0, 0)
        lblKalah.Size = New System.Drawing.Size(454, 34)
        lblKalah.TabIndex = 3
        lblKalah.Text = "Pertarungan kalah — hasil misi otomatis Death."
        lblKalah.Visible = False
        '
        'pnlFoot
        '
        pnlFoot.BackColor = System.Drawing.Color.FromArgb(24, 33, 39)
        pnlFoot.Controls.Add(btnSimpan)
        pnlFoot.Controls.Add(btnBatal)
        pnlFoot.Dock = System.Windows.Forms.DockStyle.Bottom
        pnlFoot.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
        pnlFoot.Location = New System.Drawing.Point(3, 264)
        pnlFoot.Name = "pnlFoot"
        pnlFoot.Padding = New System.Windows.Forms.Padding(12, 8, 12, 8)
        pnlFoot.Size = New System.Drawing.Size(494, 53)
        pnlFoot.TabIndex = 1
        '
        'btnSimpan
        '
        btnSimpan.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        btnSimpan.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default
        btnSimpan.Depth = 0
        btnSimpan.HighEmphasis = True
        btnSimpan.Icon = Nothing
        btnSimpan.Location = New System.Drawing.Point(406, 10)
        btnSimpan.Margin = New System.Windows.Forms.Padding(4)
        btnSimpan.MouseState = MaterialSkin.MouseState.HOVER
        btnSimpan.Name = "btnSimpan"
        btnSimpan.NoAccentTextColor = System.Drawing.Color.Empty
        btnSimpan.Size = New System.Drawing.Size(74, 36)
        btnSimpan.TabIndex = 0
        btnSimpan.Text = "Simpan"
        btnSimpan.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained
        btnSimpan.UseAccentColor = True
        btnSimpan.UseVisualStyleBackColor = True
        '
        'btnBatal
        '
        btnBatal.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        btnBatal.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default
        btnBatal.Depth = 0
        btnBatal.HighEmphasis = True
        btnBatal.Icon = Nothing
        btnBatal.Location = New System.Drawing.Point(324, 10)
        btnBatal.Margin = New System.Windows.Forms.Padding(4)
        btnBatal.MouseState = MaterialSkin.MouseState.HOVER
        btnBatal.Name = "btnBatal"
        btnBatal.NoAccentTextColor = System.Drawing.Color.Empty
        btnBatal.Size = New System.Drawing.Size(64, 36)
        btnBatal.TabIndex = 1
        btnBatal.Text = "Batal"
        btnBatal.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined
        btnBatal.UseAccentColor = False
        btnBatal.UseVisualStyleBackColor = True
        '
        'ResultDialog
        '
        AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        BackColor = System.Drawing.Color.FromArgb(13, 18, 22)
        ClientSize = New System.Drawing.Size(500, 320)
        Controls.Add(pnlBody)
        Controls.Add(pnlFoot)
        Name = "ResultDialog"
        Padding = New System.Windows.Forms.Padding(3, 64, 3, 3)
        Sizable = False
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Text = "Laporan Hasil Misi"
        pnlBody.ResumeLayout(False)
        tblSifat.ResumeLayout(False)
        pnlFoot.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlBody As System.Windows.Forms.Panel
    Friend WithEvents tNamaEntitas As MaterialSkin.Controls.MaterialTextBox2
    Friend WithEvents lblSifat As System.Windows.Forms.Label
    Friend WithEvents tblSifat As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnJinak As System.Windows.Forms.Button
    Friend WithEvents btnJahat As System.Windows.Forms.Button
    Friend WithEvents lblKalah As System.Windows.Forms.Label
    Friend WithEvents pnlFoot As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnSimpan As MaterialSkin.Controls.MaterialButton
    Friend WithEvents btnBatal As MaterialSkin.Controls.MaterialButton
End Class
