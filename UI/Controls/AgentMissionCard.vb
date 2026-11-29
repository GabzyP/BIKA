Imports FontAwesome.Sharp

''' <summary>
''' Kartu misi untuk Dek Agen, dibangun dari satu baris hasil ListAsync("misi_agen")
''' (kolom: id, nomor, properti, alamat, tier, status, ditolak, kelas, dugaan_entitas, risiko, status_at, permintaan).
''' </summary>
Public Class AgentMissionCard
    Inherits GamePanel
    Public ReadOnly Row As DataRow
    Public ReadOnly MissionId As Integer
    Public Event Dipilih(card As AgentMissionCard)
    Public Event TerimaClicked(card As AgentMissionCard)
    Public Event TolakClicked(card As AgentMissionCard)
    Public Event MintaClicked(card As AgentMissionCard)
    Public Event FightClicked(card As AgentMissionCard)
    Private _terpilih As Boolean

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Terpilih As Boolean
        Get
            Return _terpilih
        End Get
        Set(value As Boolean)
            _terpilih = value
            WarnaBorder = If(value, GameTheme.Teal, GameTheme.Garis)
            TebalBorder = If(value, 2.5F, 1.0F)
            Invalidate()
        End Set
    End Property

    Public Sub New(r As DataRow)
        Row = r
        MissionId = GameTheme.SafeInt(r, "id")
        Width = 440
        Margin = New Padding(8)
        Cursor = Cursors.Hand

        Dim tier = GameTheme.SafeInt(r, "tier")
        Dim status = GameTheme.SafeText(r, "status")
        Dim kelas = GameTheme.SafeText(r, "kelas")
        Dim ditolak = Row.Table.Columns.Contains("ditolak") AndAlso Not IsDBNull(Row("ditolak")) AndAlso CBool(Row("ditolak"))
        Dim textW = Width - 28

        Dim art As New PictureBox With {.Location = New Point(10, 10), .Size = New Size(Width - 20, 145),
            .SizeMode = PictureBoxSizeMode.Zoom, .BackColor = Color.FromArgb(10, 14, 17)}
        Dim img = GameAssets.ForClass(kelas)
        If img IsNot Nothing Then art.Image = img
        Controls.Add(art)

        Dim badge As New Label With {.Text = $"TIER {tier}", .AutoSize = True, .Font = GameTheme.FontIsi(9, True),
            .BackColor = GameTheme.TierColor(tier), .ForeColor = Color.FromArgb(13, 18, 22), .Padding = New Padding(7, 3, 7, 3),
            .Location = New Point(18, 18)}
        Dim pill As New Label With {.Text = status.ToUpper(), .AutoSize = True, .Font = GameTheme.FontKecil(8),
            .BackColor = Color.FromArgb(200, 13, 18, 22), .ForeColor = GameTheme.StatusColor(status), .Padding = New Padding(7, 3, 7, 3)}
        pill.Location = New Point(Width - pill.PreferredWidth - 26, 18)
        Controls.Add(badge) : Controls.Add(pill)
        badge.BringToFront() : pill.BringToFront()

        Dim y = 165
        Dim judul As New Label With {.Text = GameTheme.SafeText(r, "properti"), .Font = GameTheme.FontIsi(12.5F, True),
            .ForeColor = GameTheme.Teks, .Location = New Point(14, y), .AutoSize = True, .MaximumSize = New Size(textW, 0),
            .BackColor = Color.Transparent}
        Controls.Add(judul)
        y += Math.Max(26, judul.PreferredHeight + 4)

        Dim entitas = GameTheme.SafeText(r, "dugaan_entitas")
        Dim subJudul As New Label With {.Text = If(entitas <> "", $"{entitas}  •  kelas {kelas}", $"Kelas {kelas}"),
            .Font = GameTheme.FontIsi(9.5F), .ForeColor = GameTheme.Teal, .Location = New Point(14, y),
            .AutoSize = True, .MaximumSize = New Size(textW, 0), .BackColor = Color.Transparent}
        Controls.Add(subJudul)
        y += Math.Max(22, subJudul.PreferredHeight + 4)

        Dim info As New Label With {.Text = $"{GameTheme.SafeText(r, "nomor")}" & vbCrLf & GameTheme.SafeText(r, "alamat"),
            .Font = GameTheme.FontKecil(9), .ForeColor = GameTheme.TeksRedup, .Location = New Point(14, y),
            .AutoSize = True, .MaximumSize = New Size(textW, 0), .BackColor = Color.Transparent}
        Controls.Add(info)
        y += Math.Max(36, info.PreferredHeight + 6)

        If ditolak Then
            Dim b As New Label With {.Text = "✕ Kamu menolak misi ini - menunggu penugasan ulang", .Font = GameTheme.FontIsi(9, True),
                .ForeColor = GameTheme.Amber, .Location = New Point(14, y), .AutoSize = True, .MaximumSize = New Size(textW, 0),
                .BackColor = Color.Transparent}
            Controls.Add(b)
            y += Math.Max(22, b.PreferredHeight + 4)
        ElseIf GameTheme.SafeText(r, "risiko") <> "" Then
            Dim b As New Label With {.Text = "⚠ " & GameTheme.SafeText(r, "risiko"), .Font = GameTheme.FontKecil(9),
                .ForeColor = GameTheme.Merah, .Location = New Point(14, y), .AutoSize = True, .MaximumSize = New Size(textW, 0),
                .BackColor = Color.Transparent}
            Controls.Add(b)
            y += Math.Max(22, b.PreferredHeight + 4)
        End If

        Dim logistik = GameTheme.SafeText(r, "permintaan")
        Dim aksi As String
        Select Case status
            Case "Unleashed" : aksi = "⏳ Menunggu keputusanmu: terima atau tolak misi ini"
            Case "Salvation" : aksi = "🎒 Misi diterima - minta alat & perlengkapan ke logistik"
            Case "Exorcise" : aksi = If(logistik <> "", $"📦 Logistik: {logistik}  •  ", "") & "⚔ Perlengkapan di tangan - jalankan simulasi"
            Case "Contain" : aksi = "✔ Misi selesai - entitas terkendali (Contain)"
            Case "Death" : aksi = "💀 Misi gagal (Death)"
            Case Else : aksi = $"Status: {status}"
        End Select
        Dim lblAksi As New Label With {.Text = aksi, .Font = GameTheme.FontKecil(9), .ForeColor = GameTheme.Teks,
            .Location = New Point(14, y), .AutoSize = True, .MaximumSize = New Size(textW, 0), .BackColor = Color.Transparent}
        Controls.Add(lblAksi)
        y += Math.Max(28, lblAksi.PreferredHeight + 10)

        Dim hasButtons = (status = "Unleashed" OrElse status = "Salvation" OrElse status = "Exorcise")
        If hasButtons Then
            Dim pnlBtn As New TableLayoutPanel With {
                .Location = New Point(14, y),
                .Size = New Size(textW, 44),
                .BackColor = Color.Transparent,
                .RowCount = 1
            }
            pnlBtn.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

            If status = "Unleashed" Then
                pnlBtn.ColumnCount = 2
                pnlBtn.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
                pnlBtn.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))

                Dim btnTrm As New Button With {
                    .Text = "✔ TERIMA", .Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 5, 0),
                    .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(0, 77, 64), .ForeColor = GameTheme.Teal,
                    .Font = GameTheme.FontIsi(9.5F, True), .Cursor = Cursors.Hand
                }
                btnTrm.FlatAppearance.BorderColor = GameTheme.Teal
                AddHandler btnTrm.Click, Sub(s, e) RaiseEvent TerimaClicked(Me)

                Dim btnTlk As New Button With {
                    .Text = "✕ TOLAK", .Dock = DockStyle.Fill, .Margin = New Padding(5, 0, 0, 0),
                    .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(62, 32, 32), .ForeColor = Color.FromArgb(255, 205, 210),
                    .Font = GameTheme.FontIsi(9.5F, True), .Cursor = Cursors.Hand
                }
                btnTlk.FlatAppearance.BorderColor = GameTheme.Merah
                AddHandler btnTlk.Click, Sub(s, e) RaiseEvent TolakClicked(Me)

                pnlBtn.Controls.Add(btnTrm, 0, 0)
                pnlBtn.Controls.Add(btnTlk, 1, 0)
            ElseIf status = "Salvation" Then
                pnlBtn.ColumnCount = 1
                pnlBtn.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))

                Dim btnTas As New IconButton With {
                    .Text = " Minta Alat", .IconChar = IconChar.BagShopping, .IconColor = GameTheme.Teal, .IconSize = 22,
                    .TextImageRelation = TextImageRelation.ImageBeforeText, .ImageAlign = ContentAlignment.MiddleCenter,
                    .TextAlign = ContentAlignment.MiddleCenter, .Dock = DockStyle.Fill, .Margin = New Padding(0),
                    .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(0, 77, 64), .ForeColor = GameTheme.Teal,
                    .Font = GameTheme.FontIsi(10.0F, True), .Cursor = Cursors.Hand
                }
                btnTas.FlatAppearance.BorderColor = GameTheme.Teal
                Dim tt As New ToolTip()
                tt.SetToolTip(btnTas, "Minta Alat & Perlengkapan ke Logistik")
                AddHandler btnTas.Click, Sub(s, e) RaiseEvent MintaClicked(Me)

                pnlBtn.Controls.Add(btnTas, 0, 0)
            ElseIf status = "Exorcise" Then
                pnlBtn.ColumnCount = 1
                pnlBtn.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))

                Dim btnFight As New Button With {
                    .Text = "⚔ FIGHT", .Dock = DockStyle.Fill, .Margin = New Padding(0),
                    .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(80, 52, 12), .ForeColor = GameTheme.Amber,
                    .Font = GameTheme.FontIsi(10.5F, True), .Cursor = Cursors.Hand
                }
                btnFight.FlatAppearance.BorderColor = GameTheme.Amber
                AddHandler btnFight.Click, Sub(s, e) RaiseEvent FightClicked(Me)

                pnlBtn.Controls.Add(btnFight, 0, 0)
            End If

            Controls.Add(pnlBtn)
            y += 56
        Else
            y += 6
        End If

        Height = Math.Max(360, y)

        AddHandler Me.Click, Sub(s, e) RaiseEvent Dipilih(Me)
        For Each c As Control In Controls
            If TypeOf c Is Label OrElse TypeOf c Is PictureBox Then
                AddHandler c.Click, Sub(s, e) RaiseEvent Dipilih(Me)
            End If
        Next
    End Sub
End Class
