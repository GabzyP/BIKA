''' <summary>
''' Kartu sel karantina, dari satu baris ListAsync("karantina")
''' (kolom: id, nama, kelas, tier, lokasi, sel_no, status, segel_persen, rehab_persen, rehab_selesai).
''' Segel di bawah 25% membuat border menyala merah - sama seperti logika MistyRose di KepalaPanel lama.
''' Juga berisi CollectionCard untuk entitas jinak di koleksi Kepala Biro.
''' Taruh di folder Controls\. Membutuhkan paket 1 dan GameBar (paket 3).
''' </summary>
Public Class CellCard
    Inherits GamePanel
    Public ReadOnly Row As DataRow
    Public ReadOnly EntitasId As Integer
    Public Event Dipilih(card As CellCard)
    Private _terpilih As Boolean

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Terpilih As Boolean
        Get
            Return _terpilih
        End Get
        Set(value As Boolean)
            _terpilih = value
            WarnaBorder = If(value, GameTheme.Teal, If(SegelKritis, GameTheme.Merah, GameTheme.Garis))
            TebalBorder = If(value, 2.5F, 1.0F)
            Invalidate()
        End Set
    End Property

    Public ReadOnly Property SegelKritis As Boolean
        Get
            Return GameTheme.SafeText(Row, "lokasi") = "sel" AndAlso GameTheme.SafeNum(Row, "segel_persen") < 25
        End Get
    End Property

    Public Sub New(r As DataRow)
        Row = r
        EntitasId = GameTheme.SafeInt(r, "id")
        Size = New Size(232, 296)
        Margin = New Padding(8)
        Cursor = Cursors.Hand
        If SegelKritis Then WarnaBorder = GameTheme.Merah

        Dim diSel = GameTheme.SafeText(r, "lokasi") = "sel"
        Dim kepala As New Label With {.Text = If(diSel, $"SEL {GameTheme.SafeInt(r, "sel_no")}", "⏳ ANTRE SEL"),
            .Font = GameTheme.FontIsi(13, True), .ForeColor = If(diSel, GameTheme.Teal, GameTheme.Amber),
            .Location = New Point(12, 10), .AutoSize = True, .BackColor = Color.Transparent}
        Controls.Add(kepala)

        Dim tierBadge As New Label With {.Text = $"TIER {GameTheme.SafeInt(r, "tier")}", .AutoSize = True, .Font = GameTheme.FontIsi(8.5, True),
            .BackColor = GameTheme.TierColor(GameTheme.SafeInt(r, "tier")), .ForeColor = Color.FromArgb(13, 18, 22), .Padding = New Padding(6, 2, 6, 2)}
        tierBadge.Location = New Point(Width - tierBadge.PreferredWidth - 26, 12)
        Controls.Add(tierBadge)

        Dim art As New PictureBox With {.Location = New Point(12, 44), .Size = New Size(208, 118),
            .SizeMode = PictureBoxSizeMode.Zoom, .BackColor = Color.FromArgb(10, 14, 17)}
        Dim img = GameAssets.ForClass(GameTheme.SafeText(r, "kelas"))
        If img IsNot Nothing Then art.Image = img
        Controls.Add(art)

        Dim nama As New Label With {.Text = GameTheme.SafeText(r, "nama"), .Font = GameTheme.FontIsi(11, True),
            .ForeColor = GameTheme.Teks, .Location = New Point(12, 170), .Size = New Size(208, 22), .AutoEllipsis = True, .BackColor = Color.Transparent}
        Controls.Add(nama)

        Dim status As New Label With {.Text = $"{GameTheme.SafeText(r, "kelas")}  •  {GameTheme.SafeText(r, "status")}",
            .Font = GameTheme.FontKecil(9), .ForeColor = GameTheme.TeksRedup, .Location = New Point(12, 194), .AutoSize = True, .BackColor = Color.Transparent}
        Controls.Add(status)

        If diSel Then
            Dim segel = GameTheme.SafeNum(r, "segel_persen")
            Dim lblSegel As New Label With {.Text = "Integritas Segel", .Font = GameTheme.FontKecil(8.5),
                .ForeColor = GameTheme.TeksRedup, .Location = New Point(12, 220), .AutoSize = True, .BackColor = Color.Transparent}
            Dim bar As New GameBar With {.Location = New Point(12, 240), .Width = 208, .Height = 18,
                .WarnaIsi = If(segel < 25, GameTheme.Merah, If(segel < 60, GameTheme.Amber, GameTheme.Teal)), .Persen = CDbl(segel)}
            Controls.Add(lblSegel) : Controls.Add(bar)
            If GameTheme.SafeText(r, "status") = "Rehabilitasi" Then
                Dim rehab As New Label With {.Text = $"Rehabilitasi: {GameTheme.SafeInt(r, "rehab_persen")}%", .Font = GameTheme.FontKecil(9),
                    .ForeColor = GameTheme.Teal, .Location = New Point(12, 264), .AutoSize = True, .BackColor = Color.Transparent}
                Controls.Add(rehab)
            ElseIf segel < 25 Then
                Dim kritis As New Label With {.Text = "⚠ SEGEL KRITIS - perbarui segel sel!", .Font = GameTheme.FontIsi(8.5, True),
                    .ForeColor = GameTheme.Merah, .Location = New Point(12, 264), .AutoSize = True, .BackColor = Color.Transparent}
                Controls.Add(kritis)
            End If
        Else
            Dim antre As New Label With {.Text = "Menunggu sel kosong...", .Font = GameTheme.FontKecil(9),
                .ForeColor = GameTheme.Amber, .Location = New Point(12, 240), .AutoSize = True, .BackColor = Color.Transparent}
            Controls.Add(antre)
        End If

        AddHandler Me.Click, Sub(s, e) RaiseEvent Dipilih(Me)
        For Each c As Control In Controls
            AddHandler c.Click, Sub(s, e) RaiseEvent Dipilih(Me)
        Next
    End Sub
End Class

''' <summary>Kartu kecil entitas jinak di koleksi Kepala Biro, dari ListAsync("koleksi").</summary>
Public Class CollectionCard
    Inherits GamePanel
    Public Sub New(r As DataRow)
        Size = New Size(180, 190)
        Margin = New Padding(6)
        Dim art As New PictureBox With {.Location = New Point(10, 10), .Size = New Size(160, 96),
            .SizeMode = PictureBoxSizeMode.Zoom, .BackColor = Color.FromArgb(10, 14, 17)}
        Dim img = GameAssets.ForClass(GameTheme.SafeText(r, "kelas"))
        If img IsNot Nothing Then art.Image = img
        Controls.Add(art)
        Dim nama As New Label With {.Text = GameTheme.SafeText(r, "nama"), .Font = GameTheme.FontIsi(10, True),
            .ForeColor = GameTheme.Teks, .Location = New Point(10, 114), .Size = New Size(160, 20), .AutoEllipsis = True, .BackColor = Color.Transparent}
        Controls.Add(nama)
        Dim info As New Label With {.Text = $"{GameTheme.SafeText(r, "kelas")}  •  Tier {GameTheme.SafeInt(r, "tier")}  •  😇 Jinak",
            .Font = GameTheme.FontKecil(8.5), .ForeColor = GameTheme.Teal, .Location = New Point(10, 138), .AutoSize = True, .BackColor = Color.Transparent}
        Controls.Add(info)
    End Sub
End Class
