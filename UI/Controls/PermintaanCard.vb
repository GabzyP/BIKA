''' <summary>
''' Kartu antrean permintaan logistik, dari satu baris ListAsync("permintaan")
''' (kolom: id, misi_id, nomor, properti, tier, agen, status, dibuat_at, ringkasan).
''' </summary>
Public Class PermintaanCard
    Inherits GamePanel
    Public ReadOnly Row As DataRow
    Public ReadOnly PermintaanId As Integer
    Public ReadOnly MisiId As Integer
    Public Event Dipilih(card As PermintaanCard)
    Public Event ProsesClicked(card As PermintaanCard)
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
        PermintaanId = GameTheme.SafeInt(r, "id")
        MisiId = GameTheme.SafeInt(r, "misi_id")
        Dim status = GameTheme.SafeText(r, "status")
        Dim isMenunggu = (status = "menunggu")
        Size = New Size(318, If(isMenunggu, 252, 208))
        Margin = New Padding(8)
        Cursor = Cursors.Hand

        Dim tier = GameTheme.SafeInt(r, "tier")
        Dim warnaStatus As Color = GameTheme.Amber
        If status = "diserahkan" Then warnaStatus = GameTheme.Teal
        If status = "dibatalkan" Then warnaStatus = GameTheme.TeksRedup

        Dim badge As New Label With {.Text = $"TIER {tier}", .AutoSize = True, .Font = GameTheme.FontIsi(9, True),
            .BackColor = GameTheme.TierColor(tier), .ForeColor = Color.FromArgb(13, 18, 22), .Padding = New Padding(7, 3, 7, 3),
            .Location = New Point(14, 12)}
        Dim pill As New Label With {.Text = status.ToUpper(), .AutoSize = True, .Font = GameTheme.FontKecil(8),
            .BackColor = GameTheme.PanelLight, .ForeColor = warnaStatus, .Padding = New Padding(7, 3, 7, 3)}
        pill.Location = New Point(Width - pill.PreferredWidth - 28, 12)
        Controls.Add(badge) : Controls.Add(pill)

        Dim y = 46
        Dim judul As New Label With {.Text = GameTheme.SafeText(r, "properti"), .Font = GameTheme.FontIsi(12, True),
            .ForeColor = GameTheme.Teks, .Location = New Point(14, y), .Size = New Size(290, 24), .AutoEllipsis = True, .BackColor = Color.Transparent}
        Controls.Add(judul) : y += 26

        Dim info As New Label With {.Text = $"{GameTheme.SafeText(r, "nomor")}  •  Agen: {GameTheme.SafeText(r, "agen")}",
            .Font = GameTheme.FontKecil(9), .ForeColor = GameTheme.TeksRedup, .Location = New Point(14, y), .Size = New Size(290, 20),
            .AutoEllipsis = True, .BackColor = Color.Transparent}
        Controls.Add(info) : y += 26

        Dim isi As New Label With {.Text = "🎒 " & GameTheme.SafeText(r, "ringkasan"), .Font = GameTheme.FontIsi(9.5),
            .ForeColor = GameTheme.Teks, .Location = New Point(14, y), .Size = New Size(290, 58), .BackColor = Color.Transparent}
        Controls.Add(isi) : y += 62

        Dim tgl = ""
        If Row.Table.Columns.Contains("dibuat_at") AndAlso Not IsDBNull(Row("dibuat_at")) Then tgl = Convert.ToDateTime(Row("dibuat_at")).ToString("dd/MM/yyyy HH:mm")
        Dim kaki As New Label With {.Text = $"Diminta: {tgl}", .Font = GameTheme.FontKecil(8.5),
            .ForeColor = GameTheme.TeksRedup, .Location = New Point(14, y), .AutoSize = True, .BackColor = Color.Transparent}
        Controls.Add(kaki)
        y += 24

        If isMenunggu Then
            Dim btnProses As New Button With {
                .Text = "PROSES / SERAHKAN",
                .Location = New Point(14, y + 2),
                .Size = New Size(290, 36),
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(0, 77, 64),
                .ForeColor = GameTheme.Teal,
                .Font = GameTheme.FontIsi(9.5F, True),
                .Cursor = Cursors.Hand
            }
            btnProses.FlatAppearance.BorderColor = GameTheme.Teal
            AddHandler btnProses.Click, Sub(s, e) RaiseEvent ProsesClicked(Me)
            Controls.Add(btnProses)
        End If

        AddHandler Me.Click, Sub(s, e) RaiseEvent Dipilih(Me)
        For Each c As Control In Controls
            If Not TypeOf c Is Button Then
                AddHandler c.Click, Sub(s, e) RaiseEvent Dipilih(Me)
            End If
        Next
    End Sub
End Class
